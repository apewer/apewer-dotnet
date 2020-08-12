#if NETFX || NETCORE

using System;
using System.Collections.Generic;
using System.Text;

namespace Apewer.Surface
{

    /// <summary>由 .NET Framework 提供的标准窗体。</summary>
    public class NormalForm : System.Windows.Forms.Form
    {

        /// <summary>必需的设计器变量。</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>清理所有正在使用的资源。</summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Font = FormsUtility.DefaultFont;
            this.Text = "NormalForm";
            this.ResumeLayout(false);
        }

        #endregion

        /// <summary>构造函数。</summary>
        public NormalForm()
        {
            InitializeComponent();
        }

    }

}

#endif
