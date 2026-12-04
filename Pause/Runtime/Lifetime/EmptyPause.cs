using System;

namespace RiseOn.Utils.Pause {
    internal sealed class EmptyPause : IDisposable {
        internal static readonly EmptyPause instance = new();

        private EmptyPause() { }

        public void Dispose() { }
    }
}