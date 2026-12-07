"""Supervise maintenance tools by activity. Ctrl+C cancels the owned process tree.

The 300s inactivity budget is four times the observed 72.15s cold-read sample,
rounded up. It is a policy for silent blocked I/O, never a total runtime limit.
"""
import os
from pathlib import Path
import subprocess
import sys

def run_process(command, *, idle_seconds=300, progress_paths=(), **options):
    """Wait while output, CPU, or a declared progress file changes; Ctrl+C cancels."""
    import threading
    import time
    capture = options.pop("capture_output", False)
    check = options.pop("check", False)
    text = options.pop("text", False)
    encoding = options.pop("encoding", None) or "utf-8"
    errors = options.pop("errors", "strict")
    if "timeout" in options:
        raise TypeError("Use idle_seconds, not a process deadline")
    if idle_seconds <= 0:
        raise ValueError("idle_seconds must be positive")
    # Pipes are always drained concurrently, including callers that do not capture output.
    options.setdefault("creationflags", subprocess.CREATE_NO_WINDOW if os.name == "nt" else 0)
    if os.name != "nt":
        options.setdefault("start_new_session", True)
    process = subprocess.Popen(command, stdout=subprocess.PIPE, stderr=subprocess.PIPE, **options)
    stamp = [time.monotonic()]
    buffers = [bytearray(), bytearray()]

    def read(stream, index):
        while data := stream.read1(4096):
            stamp[0] = time.monotonic()
            if capture:
                buffers[index].extend(data)
            else:
                destination = sys.stdout if index == 0 else sys.stderr
                destination.buffer.write(data)
                destination.flush()

    readers = [threading.Thread(target=read, args=(stream, i), daemon=True)
               for i, stream in enumerate((process.stdout, process.stderr))]
    for reader in readers:
        reader.start()
    job = None
    try:
        if os.name == "nt":
            import ctypes
            from ctypes import wintypes
            kernel = ctypes.WinDLL("kernel32", use_last_error=True)
            kernel.CreateJobObjectW.argtypes = [ctypes.c_void_p, wintypes.LPCWSTR]
            kernel.CreateJobObjectW.restype = wintypes.HANDLE
            kernel.AssignProcessToJobObject.argtypes = [wintypes.HANDLE, wintypes.HANDLE]
            kernel.QueryInformationJobObject.argtypes = [wintypes.HANDLE, ctypes.c_int, ctypes.c_void_p, wintypes.DWORD, ctypes.c_void_p]
            kernel.TerminateJobObject.argtypes = [wintypes.HANDLE, wintypes.UINT]
            kernel.CloseHandle.argtypes = [wintypes.HANDLE]
            class Accounting(ctypes.Structure):
                _fields_ = [(name, ctypes.c_longlong) for name in ("user", "kernel", "period_user", "period_kernel")] + [
                    (name, wintypes.DWORD) for name in ("faults", "total", "active", "terminated")]
            job = kernel.CreateJobObjectW(None, None)
            if not job or not kernel.AssignProcessToJobObject(job, int(process._handle)):
                raise ctypes.WinError(ctypes.get_last_error())
            def cpu():
                accounting = Accounting()
                if not kernel.QueryInformationJobObject(job, 1, ctypes.byref(accounting), ctypes.sizeof(accounting), None):
                    raise ctypes.WinError(ctypes.get_last_error())
                return accounting.user + accounting.kernel
        else:
            def cpu():
                # Include descendant compilers, not just a sleeping Python/SSH parent.
                result = subprocess.run(["ps", "-axo", "pid=,ppid=,time="], capture_output=True, check=True)
                rows = [line.split() for line in result.stdout.decode().splitlines()]
                owned = {process.pid}
                while True:
                    more = {int(pid) for pid, parent, _ in rows if int(parent) in owned}
                    if more <= owned:
                        break
                    owned.update(more)
                return tuple(sorted((int(pid), value) for pid, _, value in rows if int(pid) in owned))
    except BaseException:
        process.kill()
        process.wait()
        for reader in readers:
            reader.join()
        process.stdout.close()
        process.stderr.close()
        if job:
            kernel.CloseHandle(job)
        raise
    previous = None
    announced = time.monotonic()
    try:
        while process.poll() is None:
            try:
                current_cpu = cpu()
            except (OSError, ValueError):
                if process.poll() is not None:
                    break
                raise
            files = []
            for path in progress_paths:
                try:
                    info = Path(path).stat()
                except FileNotFoundError:
                    continue
                files.append((str(path), info.st_mtime_ns, info.st_size))
            files = tuple(files)
            current = current_cpu, files
            now = time.monotonic()
            if previous is not None and current != previous:
                stamp[0] = now
            previous = current
            # Forward evidence to an outer launcher only after actual activity.
            if now - announced >= 5 and now - stamp[0] < .5:
                print("Child process progress: " + str(process.pid), file=sys.stderr, flush=True)
                announced = now
            if now - stamp[0] >= idle_seconds:
                raise TimeoutError(f"Child process {process.pid} stalled: no CPU, output or progress-file change for {idle_seconds}s: {command[0]}")
            time.sleep(.1)
    finally:
        # Also reap on Ctrl+C, monitor failures, and stalls. Never leave an owned child running.
        if job:
            # This private job owns only this invocation and its descendants.
            if not kernel.TerminateJobObject(job, 1):
                raise ctypes.WinError(ctypes.get_last_error())
        else:
            import signal
            try:
                os.killpg(process.pid, signal.SIGKILL)
            except ProcessLookupError:
                pass
        process.wait()
        for reader in readers:
            reader.join()
        process.stdout.close()
        process.stderr.close()
        if job:
            kernel.CloseHandle(job)
    values = [bytes(value) for value in buffers]
    if text:
        values = [value.decode(encoding, errors) for value in values]
    result = subprocess.CompletedProcess(command, process.returncode, *values if capture else (None, None))
    if check:
        result.check_returncode()
    return result
