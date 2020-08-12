using System;

namespace Apewer.Internals.Interop
{

    /// <summary></summary>
    /// <param name="hWnd"></param>
    /// <param name="lParam"></param>
    /// <returns></returns>
    delegate bool EnumWindowsCallBack(int hWnd, int lParam);

    /// <summary></summary>
    /// <param name="nCode"></param>
    /// <param name="wParam"></param>
    /// <param name="lParam"></param>
    /// <returns></returns>
    delegate int SetWindowsHookExHookProc(int nCode, Int32 wParam, IntPtr lParam);

}
