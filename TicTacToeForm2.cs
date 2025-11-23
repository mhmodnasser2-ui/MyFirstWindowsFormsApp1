using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyFirstWindowsFormsApp1
{
    public partial class TicTacToeForm2 : Form
    {
        public TicTacToeForm2()
        {
            InitializeComponent();
        }

        private void TicTacToeForm2_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
           
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void TicTacToeForm2_Paint(object sender, PaintEventArgs e)
        {
            //Color Black = Color.FromArgb(255, 0, 0, 0);
            //Pen pen = new Pen(Color.White);
            //pen.Width = 20;
            //pen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
            //pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;

            //e.Graphics.DrawLine(pen, 620,290, 1420,290);
            //e.Graphics.DrawLine(pen, 620, 480, 1420, 480);
            //e.Graphics.DrawLine(pen, 850, 85, 850, 680);
            //e.Graphics.DrawLine(pen, 1160, 85, 1160, 680);
        }
        
        private void TicTacToeForm2_MouseMove(object sender, MouseEventArgs e)
        {
            this.Text = $"X = {e.X} , Y = {e.Y}";
        }

        void Turn()
        {
            if (label2_Turn_Player.Text == "Player1")
            {
                label2_Turn_Player.Text = "Player2";
                label2_Turn_Player.Tag = 3;
                return;
            }

            if (label2_Turn_Player.Text == "Player2") { 
                
                label2_Turn_Player.Text = "Player1";
                label2_Turn_Player.Tag = 1;
                return;
            }
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            if (label2_Turn_Player.Text == "Player1")
            {
                pictureBox_xo_1.Image = Properties.Resources.X;
                pictureBox_xo_1.Tag = label2_Turn_Player.Tag;
            }
            else
            {
                pictureBox_xo_1.Image = Properties.Resources.O;
                pictureBox_xo_1.Tag = label2_Turn_Player.Tag;
            }
            Turn();
            pictureBox_xo_1.Enabled= false;
            Winner();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            if (label2_Turn_Player.Text == "Player1")
            {
                pictureBox_xo_2.Image = Properties.Resources.X;
                pictureBox_xo_2.Tag = label2_Turn_Player.Tag;
            }
            else
            {
                pictureBox_xo_2.Image = Properties.Resources.O;
                pictureBox_xo_2.Tag = label2_Turn_Player.Tag;
            }
            Turn();
            pictureBox_xo_2.Enabled = false;
            Winner();
        }

        private void label2_Turn_Player_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            if (label2_Turn_Player.Text == "Player1")
            {
                pictureBox_xo_3.Image = Properties.Resources.X;
                pictureBox_xo_3.Tag = label2_Turn_Player.Tag;
            }
            else
            {
                pictureBox_xo_3.Image = Properties.Resources.O;
                pictureBox_xo_3.Tag = label2_Turn_Player.Tag;
            }
            Turn();
            pictureBox_xo_3.Enabled = false;
            Winner();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            if (label2_Turn_Player.Text == "Player1")
            { 
             
                pictureBox_xo_4.Image = Properties.Resources.X;
                pictureBox_xo_4.Tag = label2_Turn_Player.Tag;
            }
            else
            {
                pictureBox_xo_4.Image = Properties.Resources.O;
                pictureBox_xo_4.Tag = label2_Turn_Player.Tag;
            }
            Turn();
            pictureBox_xo_4.Enabled = false;
            Winner();
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            if (label2_Turn_Player.Text == "Player1")
            {
                pictureBox_xo_5.Image = Properties.Resources.X;
                pictureBox_xo_5.Tag = label2_Turn_Player.Tag;
            }
            else
            {
                pictureBox_xo_5.Image = Properties.Resources.O;
                pictureBox_xo_5.Tag = label2_Turn_Player.Tag;
            }
            Turn();
            pictureBox_xo_5.Enabled = false;
            Winner();
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            if (label2_Turn_Player.Text == "Player1")
            {

                pictureBox_xo_6.Image = Properties.Resources.X;
                pictureBox_xo_6.Tag = label2_Turn_Player.Tag;
            }
            else
            {
                pictureBox_xo_6.Image = Properties.Resources.O;
                pictureBox_xo_6.Tag = label2_Turn_Player.Tag;
            }
            Turn();
            pictureBox_xo_6.Enabled = false;
            Winner();
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            if (label2_Turn_Player.Text == "Player1") { 
                
                pictureBox_xo_7.Image = Properties.Resources.X;
                pictureBox_xo_7.Tag = label2_Turn_Player.Tag;
            }
            else
            {
                pictureBox_xo_7.Image = Properties.Resources.O;
                pictureBox_xo_7.Tag = label2_Turn_Player.Tag;
            }
            Turn();
            pictureBox_xo_7.Enabled = false;
            Winner();
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            if (label2_Turn_Player.Text == "Player1") { pictureBox_xo_8.Image = Properties.Resources.X;

                pictureBox_xo_8.Tag = label2_Turn_Player.Tag;
            }
            else
            {
                pictureBox_xo_8.Image = Properties.Resources.O;
                pictureBox_xo_8.Tag = label2_Turn_Player.Tag;
            }
            Turn();
            pictureBox_xo_8.Enabled = false;
            Winner();

        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {
            if (label2_Turn_Player.Text == "Player1")
            {
                pictureBox_xo_9.Image = Properties.Resources.X;
                pictureBox_xo_9.Tag = label2_Turn_Player.Tag;
            }
            else
            {
                pictureBox_xo_9.Image = Properties.Resources.O;
                pictureBox_xo_9.Tag = label2_Turn_Player.Tag;
            }
            Turn();
            pictureBox_xo_9.Enabled = false;
            Winner();
        }
        void Winner()
        {
            if((Convert.ToInt32(pictureBox_xo_1.Tag)+ Convert.ToInt32(pictureBox_xo_2.Tag)+ Convert.ToInt32(pictureBox_xo_3.Tag))==3)
            {
                label4_Progress_Winner.Text = "Player1";
                pictureBox_xo_1.BackColor= Color.Blue;
                pictureBox_xo_2.BackColor= Color.Blue;
                pictureBox_xo_3.BackColor= Color.Blue;
            }
            if ((Convert.ToInt32(pictureBox_xo_4.Tag) + Convert.ToInt32(pictureBox_xo_5.Tag) + Convert.ToInt32(pictureBox_xo_6.Tag)) == 3)
            {
                label4_Progress_Winner.Text = "Player1";
                pictureBox_xo_4.BackColor = Color.Blue;
                pictureBox_xo_5.BackColor = Color.Blue;
                pictureBox_xo_6.BackColor = Color.Blue;
            }
            if ((Convert.ToInt32(pictureBox_xo_7.Tag) + Convert.ToInt32(pictureBox_xo_8.Tag) + Convert.ToInt32(pictureBox_xo_9.Tag)) == 3)
            {
                label4_Progress_Winner.Text = "Player1";
                pictureBox_xo_7.BackColor = Color.Blue;
                pictureBox_xo_8.BackColor = Color.Blue;
                pictureBox_xo_9.BackColor = Color.Blue;
            }




            if ((Convert.ToInt32(pictureBox_xo_1.Tag) + Convert.ToInt32(pictureBox_xo_2.Tag) + Convert.ToInt32(pictureBox_xo_3.Tag)) == 9)
            {
                label4_Progress_Winner.Text = "Player2";
                pictureBox_xo_1.BackColor = Color.Blue;
                pictureBox_xo_2.BackColor = Color.Blue;
                pictureBox_xo_3.BackColor = Color.Blue;
            }
            if ((Convert.ToInt32(pictureBox_xo_4.Tag) + Convert.ToInt32(pictureBox_xo_5.Tag) + Convert.ToInt32(pictureBox_xo_6.Tag)) == 9)
            {
                label4_Progress_Winner.Text = "Player2";
                pictureBox_xo_4.BackColor = Color.Blue;
                pictureBox_xo_5.BackColor = Color.Blue;
                pictureBox_xo_6.BackColor = Color.Blue;
            }
            if ((Convert.ToInt32(pictureBox_xo_7.Tag) + Convert.ToInt32(pictureBox_xo_8.Tag) + Convert.ToInt32(pictureBox_xo_9.Tag)) == 9)
            {
                label4_Progress_Winner.Text = "Player2";
                pictureBox_xo_7.BackColor = Color.Blue;
                pictureBox_xo_8.BackColor = Color.Blue;
                pictureBox_xo_9.BackColor = Color.Blue;
            }





            if ((Convert.ToInt32(pictureBox_xo_1.Tag) + Convert.ToInt32(pictureBox_xo_4.Tag) + Convert.ToInt32(pictureBox_xo_7.Tag)) == 3)
            {
                label4_Progress_Winner.Text = "Player1";
                pictureBox_xo_1.BackColor = Color.Blue;
                pictureBox_xo_4.BackColor = Color.Blue;
                pictureBox_xo_7.BackColor = Color.Blue;
            }
            if ((Convert.ToInt32(pictureBox_xo_2.Tag) + Convert.ToInt32(pictureBox_xo_5.Tag) + Convert.ToInt32(pictureBox_xo_8.Tag)) == 3)
            {
                label4_Progress_Winner.Text = "Player1";
                pictureBox_xo_2.BackColor = Color.Blue;
                pictureBox_xo_5.BackColor = Color.Blue;
                pictureBox_xo_8.BackColor = Color.Blue;
            }
            if ((Convert.ToInt32(pictureBox_xo_3.Tag) + Convert.ToInt32(pictureBox_xo_6.Tag) + Convert.ToInt32(pictureBox_xo_9.Tag)) == 3)
            {
                label4_Progress_Winner.Text = "Player1";
                pictureBox_xo_3.BackColor = Color.Blue;
                pictureBox_xo_6.BackColor = Color.Blue;
                pictureBox_xo_9.BackColor = Color.Blue;
            }




            if ((Convert.ToInt32(pictureBox_xo_1.Tag) + Convert.ToInt32(pictureBox_xo_4.Tag) + Convert.ToInt32(pictureBox_xo_7.Tag)) == 9)
            {
                label4_Progress_Winner.Text = "Player2";
                pictureBox_xo_1.BackColor = Color.Blue;
                pictureBox_xo_2.BackColor = Color.Blue;
                pictureBox_xo_3.BackColor = Color.Blue;
            }
            if ((Convert.ToInt32(pictureBox_xo_2.Tag) + Convert.ToInt32(pictureBox_xo_5.Tag) + Convert.ToInt32(pictureBox_xo_8.Tag)) == 9)
            {
                label4_Progress_Winner.Text = "Player2";
                pictureBox_xo_2.BackColor = Color.Blue;
                pictureBox_xo_5.BackColor = Color.Blue;
                pictureBox_xo_8.BackColor = Color.Blue;
            }
            if ((Convert.ToInt32(pictureBox_xo_3.Tag) + Convert.ToInt32(pictureBox_xo_6.Tag) + Convert.ToInt32(pictureBox_xo_9.Tag)) == 9)
            {
                label4_Progress_Winner.Text = "Player2";
                pictureBox_xo_3.BackColor = Color.Blue;
                pictureBox_xo_6.BackColor = Color.Blue;
                pictureBox_xo_9.BackColor = Color.Blue;
            }

        }
    }
}
