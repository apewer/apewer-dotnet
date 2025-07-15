namespace Apewer.WinForm
{

    /// <summary>修饰键。</summary>
    public enum ModifierKey : int
    {

        /// <summary>表示未按下任何修饰键。</summary>
        None = 0,

        /// <summary>表示按下了 ALT 键。</summary>
        ALT = 0x0001,

        /// <summary>表示按下了 CTRL 键。</summary>
        CTRL = 0x0002,

        /// <summary>表示按下了 SHIFT 键。</summary>
        SHIFT = 0x0004,

        /// <summary>表示按下了 Windows 键。</summary>
        WIN = 0x0008

    }

}