namespace GhostCosmetics
{
    partial class Startup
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Startup));
            this.guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(this.components);
            this.StartupVideo = new Guna.UI2.WinForms.Guna2PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.StartupVideo)).BeginInit();
            this.SuspendLayout();
            // 
            // guna2Elipse1
            // 
            this.guna2Elipse1.BorderRadius = 100;
            this.guna2Elipse1.TargetControl = this;
            // 
            // StartupVideo
            // 
            this.StartupVideo.Image = global::GhostCosmetics.Properties.Resources.GCP_logo_Startup;
            this.StartupVideo.ImageRotate = 0F;
            this.StartupVideo.Location = new System.Drawing.Point(-121, -10);
            this.StartupVideo.Name = "StartupVideo";
            this.StartupVideo.Size = new System.Drawing.Size(576, 354);
            this.StartupVideo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.StartupVideo.TabIndex = 0;
            this.StartupVideo.TabStop = false;
            this.StartupVideo.Click += new System.EventHandler(this.StartupVideo_Click);
            // 
            // Startup
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(334, 334);
            this.Controls.Add(this.StartupVideo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Startup";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Startup";
            ((System.ComponentModel.ISupportInitialize)(this.StartupVideo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2PictureBox StartupVideo;
        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
    }
}