using System;
using System.Windows.Forms;

namespace TaşKağıtMakas_Oyunu
{
    public partial class Form1 : Form
    {
        int rounds = 3;
        int timerPerRound = 6;
        bool gameOver = false;

        string[] CPUchoiceList = { "Taş", "Kağıt", "Makas" };
        Random rnd = new Random();

        string CPUchoice = "none";
        string playerChoice = "none";

        int playerScore = 0;
        int CPUscore = 0;

        public Form1()
        {
            InitializeComponent();
            timer1.Enabled = true;
            label2.Text = timerPerRound.ToString();
            label3.Text = "Rounds: " + rounds;
            label1.Text = "Player: 0 - CPU: 0";
        }

        private void btn_tas_Click(object sender, EventArgs e)
        {
            picplayer.Image = Properties.Resources.tas;
            playerChoice = "Taş";
        }

        private void btn_kagit_Click(object sender, EventArgs e)
        {
            picplayer.Image = Properties.Resources.kagit;
            playerChoice = "Kağıt";
        }

        private void btn_makas_Click(object sender, EventArgs e)
        {
            picplayer.Image = Properties.Resources.makas;
            playerChoice = "Makas";
        }

        private void btn_bslt_Click(object sender, EventArgs e)
        {
            playerScore = 0;
            CPUscore = 0;
            rounds = 3;
            timerPerRound = 6;
            gameOver = false;

            label1.Text = "Player: 0 - CPU: 0";
            label2.Text = timerPerRound.ToString();
            label3.Text = "Rounds: " + rounds;

            playerChoice = "none";
            CPUchoice = "none";

            picplayer.Image = Properties.Resources.soru;
            pictureBox2.Image = Properties.Resources.soru;

            timer1.Enabled = true;
        }

        private void timer1Event(object sender, EventArgs e)
        {
            if (gameOver) return;

            timerPerRound--;
            label2.Text = timerPerRound.ToString();

            if (timerPerRound == 0)
            {
                timer1.Enabled = false;

                CPUchoice = CPUchoiceList[rnd.Next(0, 3)];

                switch (CPUchoice)
                {
                    case "Taş":
                        pictureBox2.Image = Properties.Resources.tas;
                        break;
                    case "Kağıt":
                        pictureBox2.Image = Properties.Resources.kagit;
                        break;
                    case "Makas":
                        pictureBox2.Image = Properties.Resources.makas;
                        break;
                }

                checkGame();

                rounds--;
                label3.Text = "Rounds: " + rounds;

                if (rounds == 0)
                {
                    gameOver = true;

                    if (playerScore > CPUscore)
                        MessageBox.Show("OYUN BİTTİ\nKazanan: PLAYER");
                    else if (CPUscore > playerScore)
                        MessageBox.Show("OYUN BİTTİ\nKazanan: CPU");
                    else
                        MessageBox.Show("OYUN BİTTİ\nBERABERE");
                }
                else
                {
                    startNextRound();
                }
            }
        }

        private void checkGame()
        {
            if (playerChoice == "none")
            {
                MessageBox.Show("Seçim yapmadın, CPU kazandı.");
                CPUscore++;
            }
            else if (playerChoice == CPUchoice)
            {
                MessageBox.Show("BERABERE!");
            }
            else if (
                (playerChoice == "Taş" && CPUchoice == "Makas") ||
                (playerChoice == "Kağıt" && CPUchoice == "Taş") ||
                (playerChoice == "Makas" && CPUchoice == "Kağıt")
            )
            {
                MessageBox.Show("PLAYER kazandı!");
                playerScore++;
            }
            else
            {
                MessageBox.Show("CPU kazandı!");
                CPUscore++;
            }

            label1.Text = "Player: " + playerScore + " - CPU: " + CPUscore;
        }

        private void startNextRound()
        {
            timerPerRound = 6;
            label2.Text = timerPerRound.ToString();

            playerChoice = "none";
            CPUchoice = "none";

            picplayer.Image = Properties.Resources.soru;
            pictureBox2.Image = Properties.Resources.soru;

            timer1.Enabled = true;
        }
    }
}




