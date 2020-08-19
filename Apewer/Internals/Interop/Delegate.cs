using System;

namespace Apewer.Internals.Interop
{

    delegate bool EnumWindowsCallBack(int hWnd, int lParam);

    delegate int HookProc(int nCode, IntPtr wParam, IntPtr lParam);

}
