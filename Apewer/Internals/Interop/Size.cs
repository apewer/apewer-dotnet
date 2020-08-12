namespace Apewer.Internals.Interop
{

    /// <summary></summary>
    struct Size
    {
        /// <summary></summary>
        public int cx;

        /// <summary></summary>
        public int cy;

        /// <summary></summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        public Size(int x, int y)
        {
            cx = x;
            cy = y;
        }

    }

}