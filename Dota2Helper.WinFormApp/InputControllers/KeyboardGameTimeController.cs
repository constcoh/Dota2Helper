using Dota2Helper.WinFormApp.Models;
using SharpHook;
using SharpHook.Native;

namespace Dota2Helper.WinFormApp.InputControllers
{
    public class KeyboardGameTimeController : IInputController
    {
        private readonly GameTimeEventModel _model;
        private readonly TaskPoolGlobalHook _keyboardHook;
        private bool _isAltPressed;
        public KeyboardGameTimeController(
            GameTimeEventModel processor,
            TaskPoolGlobalHook keyboardHook)
        {
            _model = processor ?? throw new ArgumentNullException(nameof(processor));
            _keyboardHook = keyboardHook ?? throw new ArgumentNullException(nameof(keyboardHook));

            _keyboardHook.KeyPressed += OnKeyPressed;
            _keyboardHook.KeyReleased += OnKeyReleased;

            _isAltPressed = false;
        }

        private void OnKeyPressed(object sender, KeyboardHookEventArgs e)
        {
            e.SuppressEvent = false;

            SetAltPressedStatus(e, true);

            if (_isAltPressed)
            {
                switch (e.Data.KeyCode)
                {
                    case KeyCode.Vc1:
                        _model.Start();
                        break;
                    case KeyCode.Vc2:
                        _model.Stop();
                        break;
                }
            }
        }

        private void OnKeyReleased(object sender, KeyboardHookEventArgs e)
        {
            e.SuppressEvent = false;

            SetAltPressedStatus(e, false);
        }

        private void SetAltPressedStatus(KeyboardHookEventArgs e, bool value)
        {
            if (e.Data.KeyCode == KeyCode.VcLeftAlt ||
                e.Data.KeyCode == KeyCode.VcRightAlt)
            {
                _isAltPressed = value;
            }
        }
    }
}
