"""Exercise process supervision with real child processes; no Unity or SDK required."""
import _thread
from pathlib import Path
import sys
import tempfile
import threading
import time
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from process_progress import run_process


class ProcessTests(unittest.TestCase):
    def test_heartbeat_over_sixty_seconds(self):
        start = time.monotonic()
        result = run_process([sys.executable, '-u', '-c',
            'import time\nfor i in range(65):\n print(i, flush=True)\n time.sleep(1)'],
            capture_output=True, idle_seconds=5)
        self.assertEqual(result.returncode, 0)
        self.assertGreater(time.monotonic() - start, 60)
        self.assertIn(b'64', result.stdout)

    def test_silent_child_stalls(self):
        start = time.monotonic()
        with self.assertRaisesRegex(TimeoutError, 'stalled: no CPU, output or progress-file change'):
            run_process([sys.executable, '-c', 'import time; time.sleep(1000)'], idle_seconds=1)
        self.assertLess(time.monotonic() - start, 10)

    def test_silent_cpu_progress_in_descendant(self):
        child = 'import time\ne=time.monotonic()+3\nwhile time.monotonic()<e: pass'
        parent = 'import subprocess,sys; subprocess.run([sys.executable,"-c",' + repr(child) + '],check=True)'
        self.assertEqual(run_process([sys.executable, '-c', parent], idle_seconds=2).returncode, 0)

    def test_partial_lines_and_large_stderr_are_drained(self):
        code = 'import sys; sys.stdout.write("ok"); sys.stderr.write("e"*1000000); sys.exit(7)'
        result = run_process([sys.executable, '-c', code], capture_output=True, text=True)
        self.assertEqual((result.returncode, result.stdout, len(result.stderr)), (7, 'ok', 1000000))

    def test_progress_file_renews_wait(self):
        with tempfile.TemporaryDirectory() as folder:
            progress = Path(folder)/'progress'
            code = ('import pathlib,time\np=pathlib.Path(' + repr(str(progress)) + ')\n'
                    'for i in range(15):\n p.write_text(str(i))\n time.sleep(.2)')
            self.assertEqual(run_process([sys.executable, '-c', code], progress_paths=[progress], idle_seconds=1).returncode, 0)

    def test_ctrl_c_cancels(self):
        timer = threading.Timer(1, _thread.interrupt_main)
        timer.start()
        try:
            with self.assertRaises(KeyboardInterrupt):
                run_process([sys.executable, '-c', 'import time; time.sleep(1000)'])
        finally:
            timer.cancel()
            timer.join()

    def test_total_deadline_cannot_be_passed(self):
        with self.assertRaisesRegex(TypeError, 'not a process deadline'):
            run_process([sys.executable, '-c', 'pass'], timeout=60)


if __name__ == '__main__':
    unittest.main()
