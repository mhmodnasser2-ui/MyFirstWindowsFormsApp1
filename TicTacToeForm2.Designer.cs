namespace MyFirstWindowsFormsApp1
{
    partial class TicTacToeForm2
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2_Turn_Player = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4_Progress_Winner = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.pictureBox_xo_3 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox_xo_1 = new System.Windows.Forms.PictureBox();
            this.pictureBox_xo_2 = new System.Windows.Forms.PictureBox();
            this.pictureBox_xo_4 = new System.Windows.Forms.PictureBox();
            this.pictureBox_xo_5 = new System.Windows.Forms.PictureBox();
            this.pictureBox_xo_6 = new System.Windows.Forms.PictureBox();
            this.pictureBox_xo_7 = new System.Windows.Forms.PictureBox();
            this.pictureBox_xo_8 = new System.Windows.Forms.PictureBox();
            this.pictureBox_xo_9 = new System.Windows.Forms.PictureBox();
            this.label5 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_xo_3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_xo_1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_xo_2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_xo_4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_xo_5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_xo_6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_xo_7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_xo_8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_xo_9)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Stencil", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.label1.Location = new System.Drawing.Point(176, 297);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(231, 85);
            this.label1.TabIndex = 1;
            this.label1.Text = "Turn";
            this.label1.Click += new System.EventHandler(this.label1_Click_1);
            // 
            // label2_Turn_Player
            // 
            this.label2_Turn_Player.AutoSize = true;
            this.label2_Turn_Player.Font = new System.Drawing.Font("Stencil", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2_Turn_Player.ForeColor = System.Drawing.Color.White;
            this.label2_Turn_Player.Location = new System.Drawing.Point(135, 382);
            this.label2_Turn_Player.Name = "label2_Turn_Player";
            this.label2_Turn_Player.Size = new System.Drawing.Size(349, 85);
            this.label2_Turn_Player.TabIndex = 2;
            this.label2_Turn_Player.Tag = "1";
            this.label2_Turn_Player.Text = "Player1";
            this.label2_Turn_Player.Click += new System.EventHandler(this.label2_Turn_Player_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Stencil", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.label3.Location = new System.Drawing.Point(146, 467);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(319, 85);
            this.label3.TabIndex = 3;
            this.label3.Text = "Winner";
            // 
            // label4_Progress_Winner
            // 
            this.label4_Progress_Winner.AutoSize = true;
            this.label4_Progress_Winner.Cursor = System.Windows.Forms.Cursors.Hand;
            this.label4_Progress_Winner.Font = new System.Drawing.Font("Stencil", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4_Progress_Winner.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.label4_Progress_Winner.Location = new System.Drawing.Point(146, 552);
            this.label4_Progress_Winner.Name = "label4_Progress_Winner";
            this.label4_Progress_Winner.Size = new System.Drawing.Size(502, 85);
            this.label4_Progress_Winner.TabIndex = 4;
            this.label4_Progress_Winner.Text = "In Progress";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Black;
            this.button1.Font = new System.Drawing.Font("Stencil", 26F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.button1.Location = new System.Drawing.Point(44, 677);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(469, 98);
            this.button1.TabIndex = 5;
            this.button1.Text = "Reset Gmae";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // pictureBox_xo_3
            // 
            this.pictureBox_xo_3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureBox_xo_3.Image = global::MyFirstWindowsFormsApp1.Properties.Resources.question_mark_96;
            this.pictureBox_xo_3.Location = new System.Drawing.Point(1256, 67);
            this.pictureBox_xo_3.Name = "pictureBox_xo_3";
            this.pictureBox_xo_3.Size = new System.Drawing.Size(172, 195);
            this.pictureBox_xo_3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox_xo_3.TabIndex = 6;
            this.pictureBox_xo_3.TabStop = false;
            this.pictureBox_xo_3.Tag = "?";
            this.pictureBox_xo_3.Click += new System.EventHandler(this.pictureBox2_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::MyFirstWindowsFormsApp1.Properties.Resources.spider44;
            this.pictureBox1.Location = new System.Drawing.Point(127, -1);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(280, 282);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // pictureBox_xo_1
            // 
            this.pictureBox_xo_1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureBox_xo_1.Image = global::MyFirstWindowsFormsApp1.Properties.Resources.question_mark_96;
            this.pictureBox_xo_1.Location = new System.Drawing.Point(660, 67);
            this.pictureBox_xo_1.Name = "pictureBox_xo_1";
            this.pictureBox_xo_1.Size = new System.Drawing.Size(172, 195);
            this.pictureBox_xo_1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox_xo_1.TabIndex = 7;
            this.pictureBox_xo_1.TabStop = false;
            this.pictureBox_xo_1.Tag = "?";
            this.pictureBox_xo_1.Click += new System.EventHandler(this.pictureBox3_Click);
            // 
            // pictureBox_xo_2
            // 
            this.pictureBox_xo_2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureBox_xo_2.Image = global::MyFirstWindowsFormsApp1.Properties.Resources.question_mark_96;
            this.pictureBox_xo_2.Location = new System.Drawing.Point(964, 67);
            this.pictureBox_xo_2.Name = "pictureBox_xo_2";
            this.pictureBox_xo_2.Size = new System.Drawing.Size(172, 195);
            this.pictureBox_xo_2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox_xo_2.TabIndex = 8;
            this.pictureBox_xo_2.TabStop = false;
            this.pictureBox_xo_2.Tag = "?";
            this.pictureBox_xo_2.Click += new System.EventHandler(this.pictureBox4_Click);
            // 
            // pictureBox_xo_4
            // 
            this.pictureBox_xo_4.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureBox_xo_4.Image = global::MyFirstWindowsFormsApp1.Properties.Resources.question_mark_96;
            this.pictureBox_xo_4.Location = new System.Drawing.Point(662, 331);
            this.pictureBox_xo_4.Name = "pictureBox_xo_4";
            this.pictureBox_xo_4.Size = new System.Drawing.Size(172, 195);
            this.pictureBox_xo_4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox_xo_4.TabIndex = 9;
            this.pictureBox_xo_4.TabStop = false;
            this.pictureBox_xo_4.Tag = "?";
            this.pictureBox_xo_4.Click += new System.EventHandler(this.pictureBox5_Click);
            // 
            // pictureBox_xo_5
            // 
            this.pictureBox_xo_5.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureBox_xo_5.Image = global::MyFirstWindowsFormsApp1.Properties.Resources.question_mark_96;
            this.pictureBox_xo_5.Location = new System.Drawing.Point(964, 331);
            this.pictureBox_xo_5.Name = "pictureBox_xo_5";
            this.pictureBox_xo_5.Size = new System.Drawing.Size(172, 195);
            this.pictureBox_xo_5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox_xo_5.TabIndex = 10;
            this.pictureBox_xo_5.TabStop = false;
            this.pictureBox_xo_5.Tag = "?";
            this.pictureBox_xo_5.Click += new System.EventHandler(this.pictureBox6_Click);
            // 
            // pictureBox_xo_6
            // 
            this.pictureBox_xo_6.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureBox_xo_6.Image = global::MyFirstWindowsFormsApp1.Properties.Resources.question_mark_96;
            this.pictureBox_xo_6.Location = new System.Drawing.Point(1256, 331);
            this.pictureBox_xo_6.Name = "pictureBox_xo_6";
            this.pictureBox_xo_6.Size = new System.Drawing.Size(172, 195);
            this.pictureBox_xo_6.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox_xo_6.TabIndex = 11;
            this.pictureBox_xo_6.TabStop = false;
            this.pictureBox_xo_6.Tag = "?";
            this.pictureBox_xo_6.Click += new System.EventHandler(this.pictureBox7_Click);
            // 
            // pictureBox_xo_7
            // 
            this.pictureBox_xo_7.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureBox_xo_7.Image = global::MyFirstWindowsFormsApp1.Properties.Resources.question_mark_96;
            this.pictureBox_xo_7.Location = new System.Drawing.Point(662, 600);
            this.pictureBox_xo_7.Name = "pictureBox_xo_7";
            this.pictureBox_xo_7.Size = new System.Drawing.Size(172, 195);
            this.pictureBox_xo_7.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox_xo_7.TabIndex = 12;
            this.pictureBox_xo_7.TabStop = false;
            this.pictureBox_xo_7.Tag = "?";
            this.pictureBox_xo_7.Click += new System.EventHandler(this.pictureBox8_Click);
            // 
            // pictureBox_xo_8
            // 
            this.pictureBox_xo_8.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureBox_xo_8.Image = global::MyFirstWindowsFormsApp1.Properties.Resources.question_mark_96;
            this.pictureBox_xo_8.Location = new System.Drawing.Point(974, 600);
            this.pictureBox_xo_8.Name = "pictureBox_xo_8";
            this.pictureBox_xo_8.Size = new System.Drawing.Size(172, 195);
            this.pictureBox_xo_8.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox_xo_8.TabIndex = 13;
            this.pictureBox_xo_8.TabStop = false;
            this.pictureBox_xo_8.Tag = "?";
            this.pictureBox_xo_8.Click += new System.EventHandler(this.pictureBox9_Click);
            // 
            // pictureBox_xo_9
            // 
            this.pictureBox_xo_9.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureBox_xo_9.Image = global::MyFirstWindowsFormsApp1.Properties.Resources.question_mark_96;
            this.pictureBox_xo_9.Location = new System.Drawing.Point(1256, 600);
            this.pictureBox_xo_9.Name = "pictureBox_xo_9";
            this.pictureBox_xo_9.Size = new System.Drawing.Size(172, 195);
            this.pictureBox_xo_9.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox_xo_9.TabIndex = 14;
            this.pictureBox_xo_9.TabStop = false;
            this.pictureBox_xo_9.Tag = "?";
            this.pictureBox_xo_9.Click += new System.EventHandler(this.pictureBox10_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Stencil", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(829, -1);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(670, 85);
            this.label5.TabIndex = 15;
            this.label5.Text = "Tic Tac Toe Gmae";
            // 
            // TicTacToeForm2
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.ClientSize = new System.Drawing.Size(1575, 973);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.pictureBox_xo_9);
            this.Controls.Add(this.pictureBox_xo_8);
            this.Controls.Add(this.pictureBox_xo_7);
            this.Controls.Add(this.pictureBox_xo_6);
            this.Controls.Add(this.pictureBox_xo_5);
            this.Controls.Add(this.pictureBox_xo_4);
            this.Controls.Add(this.pictureBox_xo_2);
            this.Controls.Add(this.pictureBox_xo_1);
            this.Controls.Add(this.pictureBox_xo_3);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label4_Progress_Winner);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2_Turn_Player);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MinimizeBox = false;
            this.Name = "TicTacToeForm2";
            this.Text = "TicTacToeForm2";
            this.Load += new System.EventHandler(this.TicTacToeForm2_Load);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.TicTacToeForm2_Paint);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.TicTacToeForm2_MouseMove);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_xo_3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_xo_1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_xo_2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_xo_4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_xo_5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_xo_6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_xo_7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_xo_8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_xo_9)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2_Turn_Player;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4_Progress_Winner;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.PictureBox pictureBox_xo_3;
        private System.Windows.Forms.PictureBox pictureBox_xo_1;
        private System.Windows.Forms.PictureBox pictureBox_xo_2;
        private System.Windows.Forms.PictureBox pictureBox_xo_4;
        private System.Windows.Forms.PictureBox pictureBox_xo_5;
        private System.Windows.Forms.PictureBox pictureBox_xo_6;
        private System.Windows.Forms.PictureBox pictureBox_xo_7;
        private System.Windows.Forms.PictureBox pictureBox_xo_8;
        private System.Windows.Forms.PictureBox pictureBox_xo_9;
        private System.Windows.Forms.Label label5;
    }
}