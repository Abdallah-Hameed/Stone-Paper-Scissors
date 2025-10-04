using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Space_Stone_Paper_Scissors
{
    public partial class frmSpaceStonePaperScissors : Form
    {
        public frmSpaceStonePaperScissors()
        {
            InitializeComponent();

            this.DoubleBuffered = true;

            this.BackgroundImage = Properties.Resources.Background;

            this.BackgroundImageLayout = ImageLayout.Tile;

            btnStone.BackgroundImage = Properties.Resources.Stone;

            btnPaper.BackgroundImage = Properties.Resources.Paper;

            btnScissors.BackgroundImage = Properties.Resources.Scissors;
        }

        public enum enWinner { Player, Computer, Draw }

        enWinner Winner;

        short ComputerScore = 0;

        short PlayerScore = 0;

        short RoundNumber = 1;

        public enum enChoicese { Stone, Paper, Scissors };

        enChoicese PlayerChoice;

        public int RandomNumber()
        {
            Random Rand = new Random();

            int Number = Rand.Next(1, 4);

            return Number;
        }

        public enChoicese GetComputerChoice()
        {
            int Number = RandomNumber();

            if (Number == 1)
            {
                lblComputerChoice.Text = "Stone";

                pbComputerChoice.Image = Properties.Resources.Stone;

                return enChoicese.Stone;
            }

            else if (Number == 2)
            {
                lblComputerChoice.Text = "Paper";

                pbComputerChoice.Image = Properties.Resources.Paper;

                return enChoicese.Paper;
            }

            else
            {
                lblComputerChoice.Text = "Scissors";

                pbComputerChoice.Image = Properties.Resources.Scissors;

                return enChoicese.Scissors;
            }
        }

        public void CompareChoices()
        {
            enChoicese ComputerChoice = GetComputerChoice();

            if (PlayerChoice == enChoicese.Stone)
            {
                if (ComputerChoice == enChoicese.Stone)
                {
                    Winner = enWinner.Draw;
                }

                else if (ComputerChoice == enChoicese.Paper)
                {
                    Winner = enWinner.Computer;
                }

                else if (ComputerChoice == enChoicese.Scissors)
                {
                    Winner = enWinner.Player;
                }
            }

            else if (PlayerChoice == enChoicese.Paper)
            {
                if (ComputerChoice == enChoicese.Stone)
                {
                    Winner = enWinner.Player;
                }

                else if (ComputerChoice == enChoicese.Paper)
                {
                    Winner = enWinner.Draw;
                }

                else if (ComputerChoice == enChoicese.Scissors)
                {
                    Winner = enWinner.Computer;
                }
            }

            else if (PlayerChoice == enChoicese.Scissors)
            {
                if (ComputerChoice == enChoicese.Stone)
                {
                    Winner = enWinner.Computer;
                }

                else if (ComputerChoice == enChoicese.Paper)
                {
                    Winner = enWinner.Player;
                }

                else if (ComputerChoice == enChoicese.Scissors)
                {
                    Winner = enWinner.Draw;
                }
            }
        }

        public void RecordResultsOfRound()
        {
            RoundNumber++;

            lblRoundNumber.Text = RoundNumber.ToString();

            CompareChoices();

            if (Winner == enWinner.Player)
            {
                lblFinalResult.Text = "Winner is \nPLAYER";

                this.BackColor = Color.YellowGreen;

                PlayerScore++;

                lblPlayerScore.Text = PlayerScore.ToString();
            }

            else if (Winner == enWinner.Computer)
            {
                lblFinalResult.Text = "Winner is \nCOMPUTER";

                this.BackColor = Color.RosyBrown;

                ComputerScore++;

                lblComputerScore.Text = ComputerScore.ToString();
            }

            else if (Winner == enWinner.Draw)
            {
                lblFinalResult.Text = "DRAW";

                this.BackColor = Color.DarkKhaki;
            }
        }

        public void GetPlayerChoice(Button btn)
        {
            if (btn.Tag.ToString() == "Stone")
            {
                lblPlayerChoice.Text = "Stone";

                pbPlayerChoice.Image = Properties.Resources.Stone;

                PlayerChoice = enChoicese.Stone;
            }

            else if (btn.Tag.ToString() == "Paper")
            {
                lblPlayerChoice.Text = "Paper";

                pbPlayerChoice.Image = Properties.Resources.Paper;

                PlayerChoice = enChoicese.Paper;
            }

            else
            {
                lblPlayerChoice.Text = "Scissors";

                pbPlayerChoice.Image = Properties.Resources.Scissors;

                PlayerChoice = enChoicese.Scissors;
            }

            RecordResultsOfRound();
        }

        public void RestartGame()
        {
            RoundNumber = 1;

            PlayerScore = 0;

            ComputerScore = 0;

            lblFinalResult.Text = string.Empty;

            lblPlayerScore.Text = "0";

            lblComputerScore.Text = "0";

            lblRoundNumber.Text = "1";

            lblComputerChoice.Text = String.Empty;

            pbComputerChoice.Image = Properties.Resources.Unknown;

            pbPlayerChoice.Image = Properties.Resources.Unknown;
        }

        private void btnStone_Click(object sender, EventArgs e)
        {
            GetPlayerChoice(btnStone);
        }

        private void btnScissors_Click(object sender, EventArgs e)
        {
            GetPlayerChoice(btnScissors);
        }

        private void btnPaper_Click(object sender, EventArgs e)
        {
            GetPlayerChoice(btnPaper);
        }

        private void btnRestart_Click(object sender, EventArgs e)
        {
            RestartGame();
        }

        private void frmSpaceStonePaperScissors_Load(object sender, EventArgs e)
        {

        }
    }
}