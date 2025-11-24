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
        enum enPlayerTurn { Player1 = 1, Player2 = 2 };

        enum enWinner { Player1, Player2, Draw,InProgress }
        struct stGameStatus
        {
            public short Score;
            public enWinner Winner;
            public bool GameOver;
        }
        stGameStatus GameStatus = new stGameStatus();
        public TicTacToeForm2()
        {
            InitializeComponent();
        }

        enPlayerTurn PlayerTurn = enPlayerTurn.Player1;
        void ChangeImage(PictureBox pictureBox)
        {
            if (pictureBox.Tag.ToString() == "?")
            {
                switch (PlayerTurn)
                {
                    case enPlayerTurn.Player1:
                        pictureBox.Image = Properties.Resources.X;
                        PlayerTurn = enPlayerTurn.Player2;
                        label2_Turn_Player.Text = "Player 2";
                        GameStatus.Score++;
                        pictureBox.Tag = "X";
                        Check_Winner();
                        break;
                    case enPlayerTurn.Player2:
                        pictureBox.Image = Properties.Resources.O;
                        PlayerTurn = enPlayerTurn.Player1;
                        label2_Turn_Player.Text = "Player 1";
                        GameStatus.Score++;
                        pictureBox.Tag = "O";
                        Check_Winner();
                        break;

                }
            }
            else
            {
                MessageBox.Show("Wrong choice","Wrong",MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            if (GameStatus.Score == 9)
            {
                GameStatus.GameOver = true;
                GameStatus.Winner = enWinner.Draw;
                ENdGame();
            }
        }
        public bool Check_Value(PictureBox picture1, PictureBox picture2, PictureBox picture3)
        {
            if (picture1.Tag.ToString() != "?" && picture1.Tag.ToString() == picture2.Tag.ToString() && picture2.Tag.ToString() == picture3.Tag.ToString())
            {
                picture1.BackColor = Color.GreenYellow;
                picture2.BackColor = Color.GreenYellow;
                picture3.BackColor = Color.GreenYellow;
                if (picture1.Tag.ToString() == "X")
                {
                    GameStatus.Winner = enWinner.Player1;
                    GameStatus.GameOver = true;
                    ENdGame();
                    return true;
                }
                if (picture1.Tag.ToString() == "O")
                {

                    GameStatus.Winner = enWinner.Player2;
                    GameStatus.GameOver = true;
                    ENdGame();
                    return true;

                }
            }
            GameStatus.GameOver = false;
            return false;
        }

        void ENdGame()
        {
            label2_Turn_Player.Text = "Game Over";
            switch (GameStatus.Winner)
            {
                case enWinner.Player1:
                    label4_Progress_Winner.Text = "Player1";
                    break;
                case enWinner.Player2:
                    label4_Progress_Winner.Text = "Player2";
                    break;
                default:
                    label4_Progress_Winner.Text = "Draw";
                    break;
            }
            MessageBox.Show("Game Over", "Game Over", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LockAllButtons();
        }
        void LockAllButtons()
        {
            pictureBox_xo_1.Enabled=false;
            pictureBox_xo_2.Enabled=false;
            pictureBox_xo_3.Enabled=false;
            pictureBox_xo_4.Enabled=false;
            pictureBox_xo_5.Enabled=false;
            pictureBox_xo_6.Enabled=false;
            pictureBox_xo_7.Enabled=false;
            pictureBox_xo_8.Enabled=false;
            pictureBox_xo_9.Enabled=false;
        }
        void Check_Winner()
        {
            if (Check_Value(pictureBox_xo_1, pictureBox_xo_2, pictureBox_xo_3))
                return;
            if (Check_Value(pictureBox_xo_4, pictureBox_xo_5, pictureBox_xo_6))
                return;
            if (Check_Value(pictureBox_xo_7, pictureBox_xo_8, pictureBox_xo_9))
                return;
            if (Check_Value(pictureBox_xo_1, pictureBox_xo_4, pictureBox_xo_7))
                return;
            if (Check_Value(pictureBox_xo_2, pictureBox_xo_5, pictureBox_xo_8))
                return;
            if (Check_Value(pictureBox_xo_3, pictureBox_xo_6, pictureBox_xo_9))
                return;
            if (Check_Value(pictureBox_xo_1, pictureBox_xo_5, pictureBox_xo_9))
                return;
            if (Check_Value(pictureBox_xo_3, pictureBox_xo_5, pictureBox_xo_7))
                return;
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

       

        private void pictureBox3_Click(object sender, EventArgs e)
        {
          
            ChangeImage(pictureBox_xo_1);

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

            ChangeImage(pictureBox_xo_2);

        }

        private void label2_Turn_Player_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

            ChangeImage(pictureBox_xo_3);
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {

            ChangeImage(pictureBox_xo_4);
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {

            ChangeImage(pictureBox_xo_5);
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {

            ChangeImage(pictureBox_xo_6);
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {

            ChangeImage(pictureBox_xo_7);
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            ChangeImage(pictureBox_xo_8);

        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {

            ChangeImage(pictureBox_xo_9);
        }
        void RestartButton(PictureBox picture)
        {
            picture.Enabled = true;
            picture.Image= Properties.Resources.question_mark_96;
            picture.Tag = "?";
            picture.BackColor = Color.Transparent;
            
        }
        void RestartGame()
        {
           RestartButton(pictureBox_xo_1);
            RestartButton(pictureBox_xo_2);
            RestartButton(pictureBox_xo_3);
            RestartButton(pictureBox_xo_4);
            RestartButton(pictureBox_xo_5);
            RestartButton(pictureBox_xo_6);
            RestartButton(pictureBox_xo_7);
            RestartButton(pictureBox_xo_8);
            RestartButton(pictureBox_xo_9);
            PlayerTurn = enPlayerTurn.Player1;
            label2_Turn_Player.Text = "Player 1";
            GameStatus.Score = 0;
            GameStatus.GameOver=false;
            GameStatus.Winner=enWinner.InProgress;
            label4_Progress_Winner.Text = "In Progress";
        }
        private void button1_Click_1(object sender, EventArgs e)
        {
            RestartGame();
        }
    }
}
