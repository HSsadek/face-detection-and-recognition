namespace YuzTanimaProjesi
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            picCamera = new PictureBox();
            btnStart = new Button();
            btnStop = new Button();
            timer1 = new System.Windows.Forms.Timer(components);
            txtAd = new TextBox();
            btnYuzEkle = new Button();
            btnEgit = new Button();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)picCamera).BeginInit();
            SuspendLayout();
            // 
            // picCamera
            // 
            picCamera.BorderStyle = BorderStyle.FixedSingle;
            picCamera.Location = new Point(12, 12);
            picCamera.Name = "picCamera";
            picCamera.Size = new Size(931, 510);
            picCamera.SizeMode = PictureBoxSizeMode.StretchImage;
            picCamera.TabIndex = 0;
            picCamera.TabStop = false;
            // 
            // btnStart
            // 
            btnStart.BackColor = Color.FromArgb(128, 255, 128);
            btnStart.Location = new Point(958, 82);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(75, 30);
            btnStart.TabIndex = 1;
            btnStart.Text = "start";
            btnStart.UseVisualStyleBackColor = false;
            btnStart.Click += btnStart_Click;
            // 
            // btnStop
            // 
            btnStop.BackColor = Color.Red;
            btnStop.Location = new Point(958, 118);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(75, 31);
            btnStop.TabIndex = 2;
            btnStop.Text = "stop";
            btnStop.UseVisualStyleBackColor = false;
            btnStop.Click += btnStop_Click;
            // 
            // timer1
            // 
            timer1.Interval = 30;
            timer1.Tick += timer1_Tick;
            // 
            // txtAd
            // 
            txtAd.BackColor = Color.White;
            txtAd.BorderStyle = BorderStyle.None;
            txtAd.ForeColor = Color.Black;
            txtAd.Location = new Point(1062, 48);
            txtAd.Multiline = true;
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(193, 41);
            txtAd.TabIndex = 3;
            // 
            // btnYuzEkle
            // 
            btnYuzEkle.BackColor = Color.FromArgb(128, 255, 128);
            btnYuzEkle.Location = new Point(1062, 105);
            btnYuzEkle.Name = "btnYuzEkle";
            btnYuzEkle.Size = new Size(193, 59);
            btnYuzEkle.TabIndex = 4;
            btnYuzEkle.Text = "Add";
            btnYuzEkle.UseVisualStyleBackColor = false;
            btnYuzEkle.Click += btnYuzEkle_Click;
            // 
            // btnEgit
            // 
            btnEgit.BackColor = Color.FromArgb(255, 128, 0);
            btnEgit.Location = new Point(1062, 181);
            btnEgit.Name = "btnEgit";
            btnEgit.Size = new Size(193, 59);
            btnEgit.TabIndex = 5;
            btnEgit.Text = "Train Model";
            btnEgit.UseVisualStyleBackColor = false;
            btnEgit.Click += btnEgit_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(949, 60);
            label1.Name = "label1";
            label1.Size = new Size(107, 19);
            label1.TabIndex = 6;
            label1.Text = "Enter The Name";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1267, 534);
            Controls.Add(label1);
            Controls.Add(btnEgit);
            Controls.Add(btnYuzEkle);
            Controls.Add(txtAd);
            Controls.Add(btnStop);
            Controls.Add(btnStart);
            Controls.Add(picCamera);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)picCamera).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox picCamera;
        private Button btnStart;
        private Button btnStop;
        private System.Windows.Forms.Timer timer1;
        private TextBox txtAd;
        private Button btnYuzEkle;
        private Button btnEgit;
        private Label label1;
    }
}
