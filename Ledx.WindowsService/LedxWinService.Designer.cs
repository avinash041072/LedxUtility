namespace Ledx.WindowsService
{
    partial class LedxWinService
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.winServiceTimer = new System.Timers.Timer();
            ((System.ComponentModel.ISupportInitialize)(this.winServiceTimer)).BeginInit();
            // 
            // winServiceTimer
            // 
            this.winServiceTimer.Enabled = true;
            this.winServiceTimer.Interval = 60000D;
            this.winServiceTimer.Elapsed += new System.Timers.ElapsedEventHandler(this.winServiceTimer_Elapsed);
            // 
            // LedxWinService
            // 
            this.ServiceName = "LedxWinService";
            ((System.ComponentModel.ISupportInitialize)(this.winServiceTimer)).EndInit();

        }

        #endregion

        private System.Timers.Timer winServiceTimer;
    }
}
