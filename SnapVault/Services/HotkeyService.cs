using System.Runtime.InteropServices;
using SnapVault.Core.Models;

namespace SnapVault.Services
{
    public class HotkeyService : IDisposable
    {
        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        private const int WM_HOTKEY = 0x0312;
        private const uint MOD_NOREPEAT = 0x4000;

        private readonly HotkeyWindow _window;
        private readonly Dictionary<int, Action> _actions = new();
        private int _nextId = 9000;

        public HotkeyService()
        {
            _window = new HotkeyWindow();
            _window.HotkeyPressed += OnHotkeyPressed;
        }

        public int Register(HotkeyBinding binding, Action action)
        {
            int id = _nextId++;
            uint modifiers = (uint)binding.Modifiers | MOD_NOREPEAT;
            uint vk = (uint)binding.Key;

            bool success = RegisterHotKey(_window.Handle, id, modifiers, vk);
            if (success)
            {
                _actions[id] = action;
                return id;
            }

            success = RegisterHotKey(_window.Handle, id, (uint)binding.Modifiers, vk);
            if (success)
            {
                _actions[id] = action;
                return id;
            }

            return -1;
        }

        public void Unregister(int id)
        {
            if (_actions.ContainsKey(id))
            {
                UnregisterHotKey(_window.Handle, id);
                _actions.Remove(id);
            }
        }

        public void UnregisterAll()
        {
            foreach (int id in _actions.Keys.ToList())
                UnregisterHotKey(_window.Handle, id);
            _actions.Clear();
            _nextId = 9000;
        }

        private void OnHotkeyPressed(int id)
        {
            if (_actions.TryGetValue(id, out Action? action))
            {
                try { action?.Invoke(); }
                catch { }
            }
        }

        public void Dispose()
        {
            UnregisterAll();
            _window.Dispose();
        }

        private class HotkeyWindow : NativeWindow, IDisposable
        {
            public event Action<int>? HotkeyPressed;

            public HotkeyWindow()
            {
                CreateHandle(new CreateParams());
            }

            protected override void WndProc(ref Message m)
            {
                if (m.Msg == WM_HOTKEY)
                    HotkeyPressed?.Invoke(m.WParam.ToInt32());
                base.WndProc(ref m);
            }

            public void Dispose() => DestroyHandle();
        }
    }
}
