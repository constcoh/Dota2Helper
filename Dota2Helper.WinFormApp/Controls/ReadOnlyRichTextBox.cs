using System;
using System.Windows.Forms;

namespace Dota2Helper.WinFormApp.Controls
{
    public class ReadOnlyRichTextBox : RichTextBox
    {
        private const int WmSetFocus = 0x0007;
        private const int WmContextMenu = 0x007B;
        private const int WmMouseMove = 0x0200;
        private const int WmLButtonDown = 0x0201;
        private const int WmLButtonUp = 0x0202;
        private const int WmLButtonDblClk = 0x0203;
        private const int WmRButtonDown = 0x0204;
        private const int WmRButtonUp = 0x0205;
        private const int WmRButtonDblClk = 0x0206;
        private const int WmMButtonDown = 0x0207;
        private const int WmMButtonUp = 0x0208;
        private const int WmMButtonDblClk = 0x0209;
        private const int WmMouseWheel = 0x020A;
        private const int WmMouseHWheel = 0x020E;
        private const int WmKeyDown = 0x0100;
        private const int WmKeyUp = 0x0101;
        private const int WmChar = 0x0102;
        private const int WmSysKeyDown = 0x0104;
        private const int WmSysKeyUp = 0x0105;
        private const int WmSysChar = 0x0106;

        public ReadOnlyRichTextBox()
        {
            ReadOnly = true;
            TabStop = false;
            ShortcutsEnabled = false;
            SetStyle(ControlStyles.Selectable, false);
        }

        protected override void WndProc(ref Message m)
        {
            if (DesignMode)
            {
                base.WndProc(ref m);
                return;
            }

            switch (m.Msg)
            {
                case WmMouseMove:
                case WmLButtonDown:
                case WmLButtonUp:
                case WmLButtonDblClk:
                case WmRButtonDown:
                case WmRButtonUp:
                case WmRButtonDblClk:
                case WmMButtonDown:
                case WmMButtonUp:
                case WmMButtonDblClk:
                case WmMouseWheel:
                case WmMouseHWheel:
                case WmContextMenu:
                case WmKeyDown:
                case WmKeyUp:
                case WmChar:
                case WmSysKeyDown:
                case WmSysKeyUp:
                case WmSysChar:
                    // Swallow input that could focus the control, move its caret, or change its selection.
                    return;
                case WmSetFocus:
                    // Ignore focus requests so the control never shows a caret or accepts input.
                    return;
            }

            base.WndProc(ref m);
        }
    }
}
