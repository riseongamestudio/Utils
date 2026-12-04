using System;

namespace RiseOn.Utils.Pause {
    internal sealed class PauseState<T> where T : class {
        private readonly Action<T> pause;
        private readonly Action<T> resume;
        private readonly Action pauseDefault;
        private readonly Action resumeDefault;
        private readonly Action validateDefault;
        private Func<T> factory;
        private T handler;
        private object session = new();
        private int count;
        private bool sealedRegistration;
        private bool transitioning;

        internal PauseState(Action<T> pause, Action<T> resume, Action pauseDefault, Action resumeDefault, Action validateDefault) {
            this.pause = pause;
            this.resume = resume;
            this.pauseDefault = pauseDefault;
            this.resumeDefault = resumeDefault;
            this.validateDefault = validateDefault;
        }

        internal bool IsPaused => count > 0;

        internal void Register(Func<T> registered) {
            if (registered == null) throw new ArgumentNullException(nameof(registered));
            if (factory != null) throw new InvalidOperationException("PAUSE002: Several handlers registered for this seam. Keep one implementation per seam.");
            if (sealedRegistration || transitioning) throw new InvalidOperationException("Pause handlers are fixed before the first caller and scene loading.");
            factory = registered;
        }

        internal void Seal() {
            sealedRegistration = true;
        }

        internal IDisposable Acquire() {
            if (transitioning) throw new InvalidOperationException("A pause handler cannot acquire or release requests inside its transition.");
            sealedRegistration = true;
            if (count > 0) {
                if (factory == null) validateDefault();
                checked { ++count; }
                return new Request(this, session);
            }

            transitioning = true;
            try {
                if (factory != null && handler == null) handler = factory() ?? throw new InvalidOperationException("A generated pause factory returned null.");
                count = 1;
                if (handler != null) pause(handler);
                else pauseDefault();
                return new Request(this, session);
            } catch {
                count = 0;
                throw;
            } finally {
                transitioning = false;
            }
        }

        private void Release(object acquiredSession, ref PauseState<T> requestOwner) {
            if (!ReferenceEquals(session, acquiredSession)) { requestOwner = null; return; }
            if (transitioning) throw new InvalidOperationException("A pause handler cannot acquire or release requests inside its transition.");
            if (count is 0) { requestOwner = null; return; }
            if (factory == null) validateDefault();
            // Consume the request before invoking a callback that can fail.
            requestOwner = null;
            if (--count > 0) return;

            transitioning = true;
            try {
                if (handler != null) resume(handler);
                else resumeDefault();
            } finally {
                transitioning = false;
            }
        }

        internal void Reset() {
            if (transitioning) throw new InvalidOperationException("A pause handler cannot reset a session inside its transition.");
            bool wasPaused = count > 0;
            session = new object();
            count = 0;
            transitioning = true;
            try {
                if (wasPaused) {
                    if (handler != null) resume(handler);
                    else resumeDefault();
                }
            } finally {
                factory = null;
                handler = null;
                sealedRegistration = false;
                transitioning = false;
            }
        }

        private sealed class Request : IDisposable {
            private PauseState<T> owner;
            private readonly object session;

            internal Request(PauseState<T> owner, object session) {
                this.owner = owner;
                this.session = session;
            }

            public void Dispose() {
                if (owner == null) return;
                owner.Release(session, ref owner);
            }
        }
    }
}