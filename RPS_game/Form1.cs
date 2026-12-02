using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace RPS_game
{
    public partial class RPS_Form : Form
    {
        // private GameDisplay _display = new GameDisplay();
        public RPS_Form()
        {
            InitializeComponent();
            playButtonsDisabled();
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.Image = Properties.Resources.user_default_picture;

            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.Image = Properties.Resources.computer_default_picture;

        }
         public void setPlayerImage(Image playerImage)
        {
            pictureBox1.Image = playerImage;
        }
        private void startButton_Click(object sender, EventArgs e)
        {
            playButtonsEnabled();
            pictureBox1.Image = Properties.Resources.user_default_picture;
            pictureBox2.Image = Properties.Resources.computer_default_picture;
            startButton.Enabled = false;


        }

        private void playButtonsDisabled()
        {
            buttonROCK.Enabled = false;
            buttonPAPER.Enabled = false;
            buttonSCISSORS.Enabled = false;
        }
        private void playButtonsEnabled()
        {
            buttonROCK.Enabled = true;
            buttonPAPER.Enabled = true;
            buttonSCISSORS.Enabled = true;
        }

        private async Task playingRound(int move)
        {
            playButtonsDisabled();
            label2.Text = "Computah is thinking...";
            await Task.Delay(2000);
            RoundResult result = GameDisplay.Gameplay(move);
            label2.Text = result.message;
            playButtonsEnabled();

            if (result.outcome == gameResults.PLAYER_WIN)
            {

                pictureBox1.Image = Properties.Resources.user_won_picture;
                pictureBox2.Image = Properties.Resources.computer_lost_picture;
            }
            else if (result.outcome == gameResults.COMPUTER_WIN)
            {
                pictureBox1.Image = Properties.Resources.user_lost_picture;
                pictureBox2.Image = Properties.Resources.computer_won_picture_computerhappy;
            }
            else
            {
                pictureBox1.Image = Properties.Resources.user_draw_picture;
                pictureBox2.Image = Properties.Resources.computer_draw_picture;
            }
        }
        

        private async void buttonROCK_Click(object sender, EventArgs e)
        {
            await playingRound(1);
            startButton.Enabled = true;
            playButtonsDisabled();
        }
        private async void buttonPAPER_Click(object sender, EventArgs e)
        {
            await playingRound(2);
            startButton.Enabled = true;
            playButtonsDisabled();
        }
        private async void buttonSCISSORS_Click(object sender, EventArgs e)
        {
            await playingRound(3);
            startButton.Enabled = true;
            playButtonsDisabled();
        }
        
       
      

        
    }
}
