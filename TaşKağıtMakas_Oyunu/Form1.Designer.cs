namespace TaşKağıtMakas_Oyunu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            btn_tas = new Button();
            btn_kagit = new Button();
            btn_makas = new Button();
            btn_bslt = new Button();
            picplayer = new PictureBox();
            pictureBox2 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)picplayer).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // btn_tas
            // 
            btn_tas.Location = new Point(40, 126);
            btn_tas.Margin = new Padding(4);
            btn_tas.Name = "btn_tas";
            btn_tas.Size = new Size(179, 90);
            btn_tas.TabIndex = 0;
            btn_tas.Text = "TAŞ";
            btn_tas.UseVisualStyleBackColor = true;
            btn_tas.Click += btn_tas_Click;
            // 
            // btn_kagit
            // 
            btn_kagit.Location = new Point(40, 251);
            btn_kagit.Margin = new Padding(4);
            btn_kagit.Name = "btn_kagit";
            btn_kagit.Size = new Size(179, 90);
            btn_kagit.TabIndex = 1;
            btn_kagit.Text = "KAĞIT";
            btn_kagit.UseVisualStyleBackColor = true;
            btn_kagit.Click += btn_kagit_Click;
            // 
            // btn_makas
            // 
            btn_makas.Location = new Point(40, 369);
            btn_makas.Margin = new Padding(4);
            btn_makas.Name = "btn_makas";
            btn_makas.Size = new Size(179, 90);
            btn_makas.TabIndex = 2;
            btn_makas.Text = "MAKAS";
            btn_makas.UseVisualStyleBackColor = true;
            btn_makas.Click += btn_makas_Click;
            // 
            // btn_bslt
            // 
            btn_bslt.Location = new Point(794, 473);
            btn_bslt.Margin = new Padding(4);
            btn_bslt.Name = "btn_bslt";
            btn_bslt.Size = new Size(209, 78);
            btn_bslt.TabIndex = 3;
            btn_bslt.Text = "TEKRAR BAŞLAT";
            btn_bslt.UseVisualStyleBackColor = true;
            btn_bslt.Click += btn_bslt_Click;
            // 
            // picplayer
            // 
            picplayer.Image = (Image)resources.GetObject("picplayer.Image");
            picplayer.Location = new Point(262, 126);
            picplayer.Margin = new Padding(4);
            picplayer.Name = "picplayer";
            picplayer.Size = new Size(191, 333);
            picplayer.SizeMode = PictureBoxSizeMode.Zoom;
            picplayer.TabIndex = 4;
            picplayer.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.soru;
            pictureBox2.Location = new Point(698, 126);
            pictureBox2.Margin = new Padding(4);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(191, 333);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 5;
            pictureBox2.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            label1.Location = new Point(485, 152);
            label1.Name = "label1";
            label1.Size = new Size(206, 32);
            label1.TabIndex = 6;
            label1.Text = "Player: 0 - CPU:0";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label2.Location = new Point(556, 251);
            label2.Name = "label2";
            label2.Size = new Size(28, 32);
            label2.TabIndex = 7;
            label2.Text = "5";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            label3.Location = new Point(511, 395);
            label3.Name = "label3";
            label3.Size = new Size(96, 32);
            label3.TabIndex = 8;
            label3.Text = "Round:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(327, 71);
            label4.Name = "label4";
            label4.Size = new Size(58, 21);
            label4.TabIndex = 9;
            label4.Text = "Player";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(762, 71);
            label5.Name = "label5";
            label5.Size = new Size(42, 21);
            label5.TabIndex = 10;
            label5.Text = "CPU";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1053, 564);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox2);
            Controls.Add(picplayer);
            Controls.Add(btn_bslt);
            Controls.Add(btn_makas);
            Controls.Add(btn_kagit);
            Controls.Add(btn_tas);
            Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            Margin = new Padding(4);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)picplayer).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn_tas;
        private Button btn_kagit;
        private Button btn_makas;
        private Button btn_bslt;
        private PictureBox picplayer;
        private PictureBox pictureBox2;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private System.Windows.Forms.Timer timer1;
    }
}
