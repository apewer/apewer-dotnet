using System.Runtime.InteropServices;

namespace Apewer.Internals.Interop
{

    /// <summary>声明键盘钩子的封送结构类型</summary>
    [StructLayout(LayoutKind.Sequential)]
    class KeyboardHookStruct
    {
        /// <summary>虚似键盘码，范围 1 - 254。</summary>
        public int vkCode;
        /// <summary>硬件扫描码。</summary>
        public int scanCode;
        /// <summary></summary>
        public int flags;
        /// <summary></summary>
        public int time;
        /// <summary></summary>
        public int dwExtraInfo;
    }

}
