using System;
using System.Collections.Generic;
using System.Drawing.Text;
using System.Security.Cryptography.X509Certificates;
using System.Text;


namespace RPS_game
{
    internal class GameLogic
    {
      //  public static ScoreData scoreData = new ScoreData();
        public static RoundResult Gameplay(int userChoiceNumber)
        {
         //   const string SCOREBOARD_FILENAME = "scoreboard1.json";
            RoundResult result = new RoundResult();
            ScoreData scoreData = JsonHelper.loadScores(JsonHelper.SCOREBOARD_FILENAME);
          
            Random random = new Random();

            // string filePath = @"C:\Users\abril\source\repos\RPS_game\scoreboard.json";

            // ScoreData scoreSavedData = JsonHelper.loadScores(filePath);

            string userChoiceString = GameMovesNames.GameMovements(userChoiceNumber); 

            // Console.WriteLine(player.userName + " hits: " + userChoiceString + "\n");

            // Console.WriteLine("Now its the program's choice!\n");

            int p_Choice = random.Next(1, 4);
            string p_ChoiceString = GameMovesNames.GameMovements(p_Choice);

            // Thread.Sleep(1000);

            //Console.WriteLine(computer.userName + " hits: " + p_ChoiceString + "\n");


            //  Console.WriteLine();
            // Console.WriteLine(p_ChoiceString + " vs " + userChoiceString);

            //DRAW
            if (userChoiceNumber == p_Choice)
            {
                //  Console.WriteLine("\nDraw! Continuing..");
                //Console.WriteLine("NO POINTS AWARDED");

                result.outcome = gameResults.DRAW;
                result.message = "Draw! Continuing..!";  

                return result;
            }
            //player wins
            else if (userChoiceNumber == 1 && p_Choice == 3 || userChoiceNumber == 2 && p_Choice == 1 || userChoiceNumber == 3 && p_Choice == 2)
            {

                // player.AddPoint();
                // Console.WriteLine("YOU WIN!");


                // return  

                result.outcome = gameResults.PLAYER_WIN;
                result.message = "You Win!" + " User: " + userChoiceString + " beat " + "Program: " + p_ChoiceString;
                 scoreData.PlayerWins += 1;

                //scoreData.PlayerWins += 1;

           

              //  return result;

                // Console.WriteLine("Your current win count: " + player.totalPoints);


            }
            //player loses
            else
            {
                //computer.AddPoint();

                result.outcome = gameResults.COMPUTER_WIN;
                result.message = "Computer wins!" + " Program: " + p_ChoiceString + " beat " + "User: " + userChoiceString;
               scoreData.ComputerWins += 1;



             //   return result;

                //  return "The program wins!" + " Program: " +  p_ChoiceString + " beat " + "User: " + userChoiceString;

                // Console.WriteLine("THE PROGRAM WINS!");


                // Console.WriteLine("Program's current win count: " + computer.totalPoints);


            }
            JsonHelper.saveScores(JsonHelper.SCOREBOARD_FILENAME, scoreData);
            return result;



             
            //  JsonHelper.saveScores(filePath, scoreData.computerScore);

        }


    }
}
