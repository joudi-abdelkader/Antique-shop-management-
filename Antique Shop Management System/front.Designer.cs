namespace Antique_Shop_Management_System
{
    partial class front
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
            pictureBox1 = new PictureBox();
            label1 = new Label();
            progressBar1 = new ProgressBar();
            percentage = new Label();
            label3 = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.vases;
            pictureBox1.Location = new Point(12, 187);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(86, 64);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.SaddleBrown;
            label1.Location = new Point(43, 44);
            label1.Name = "label1";
            label1.Size = new Size(353, 25);
            label1.TabIndex = 1;
            label1.Text = "Antique Shop Mangement System";
            // 
            // progressBar1
            // 
            progressBar1.ForeColor = Color.LightGoldenrodYellow;
            progressBar1.Location = new Point(104, 233);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(307, 18);
            progressBar1.TabIndex = 2;
            // 
            // percentage
            // 
            percentage.AutoSize = true;
            percentage.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            percentage.ForeColor = Color.SaddleBrown;
            percentage.Location = new Point(187, 112);
            percentage.Name = "percentage";
            percentage.Size = new Size(60, 25);
            percentage.TabIndex = 1;
            percentage.Text = "%%";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.SaddleBrown;
            label3.Location = new Point(104, 208);
            label3.Name = "label3";
            label3.Size = new Size(148, 22);
            label3.TabIndex = 1;
            label3.Text = "Loading Modules";
            // 
            // timer1
            // 
            timer1.Tick += timer1_Tick;
            // 
            // front
            // 
            AutoScaleDimensions = new SizeF(8F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.PeachPuff;
            ClientSize = new Size(427, 285);
            Controls.Add(progressBar1);
            Controls.Add(label3);
            Controls.Add(percentage);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ForeColor = SystemColors.ControlText;
            FormBorderStyle = FormBorderStyle.None;
            Name = "front";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += front_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label label1;
        private ProgressBar progressBar1;
        private Label percentage;
        private Label label3;
        private System.Windows.Forms.Timer timer1;
    }
}
