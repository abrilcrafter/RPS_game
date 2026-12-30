using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace RPS_game
{
   
    public partial class ScoreboardForm : Form
    {
     
        public ScoreboardForm()
        {  
           
            InitializeComponent();
            showScore();

        }
        private void showScore()
        {


            try
            {
                
               ScoreData scoreData = JsonHelper.loadScores(JsonHelper.SCOREBOARD_FILENAME);

                playerlabel.Text = scoreData.PlayerWins.ToString();
                computerlabel.Text = scoreData.ComputerWins.ToString();
               
                    
                     
               
            }catch (Exception ex) {
                tempErrorLabel.Visible = true;
                tempErrorLabel.Text = ex.Message;

                }
            

           
            
        }
    }
}
