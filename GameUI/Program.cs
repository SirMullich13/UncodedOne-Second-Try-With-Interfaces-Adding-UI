using UncodedOne_Second_Try_With_Interfaces;


namespace GameUI
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            //create the players
            IPlayer player1 = new HumanPlayer();
            IPlayer player2 = new HumanPlayer();

            //create your parties and add characters
            Party heroes = new Party();
            heroes.Characters.Add(new TrueProgrammer("BRIAN", null));
            heroes.Characters.Add(new Skeleton(null));
            Party monsters = new Party();
            monsters.Characters.Add(new Skeleton(null));

            Battle battle = new Battle(player1, player2, heroes, monsters);

            //NEW CODE WRITTEN 12/23/2026
            GameUI newGame = new GameUI(battle);

            //GAME EXECUTION
            //StartBattle() calls RunIndividualTurn() on the first character 
            battle.StartBattle();

            //<listen for which button is clicked>
            //<execute that button's logic>
            newGame.UpdateUI();

            //<go to the next character in the party>
            battle.GetNextCharacter(battle.NextCharacter);
            battle.RunIndividualTurn(battle.NextCharacter);
        
            Application.Run(newGame);
            //NOTHING BELOW APPLICATION.RUN WILL EXECUTE UNTIL THE GAMEUI WINDOW CLOSES.
        }
        //<unsubscribe from the event CharacterTurnChanged?>


    }
}