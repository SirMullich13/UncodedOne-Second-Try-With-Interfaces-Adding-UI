using System.Reflection.Metadata;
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

            //GAME SETUP
            //create the players
            IPlayer player1 = new HumanPlayer();
            IPlayer player2 = new HumanPlayer();

            //HEROES PARTY SETUP
            Party heroes = new Party();

            //NEW CODE WRITTEN 1/1/2027
            //this party holds dead hero Characters so their stats are accessible later in the UI
            Party defeatedHeroes = new Party();
            Party defeatedMonsters = new Party();


            heroes.Characters.Add(new TrueProgrammer("BRIAN", null));
            heroes.Characters.Add(new Skeleton(null));

            //start game by adding a Sword to the heroes party collection (not equipped)
            //in index 0 of GearCollection list.
            heroes.GearCollection.Add(new Sword()); //placeholder code

            //MONSTERS PARTY SETUP
            Party monsters = new Party();
            //NEW CODE WRITTEN 12/28/2026
            //the first battle's skeleton starts with a dagger equipped (he was ready for battle).
            monsters.Characters.Add(new Skeleton(new Dagger()));


            Battle battle = new Battle(player1, player2, heroes, monsters, defeatedHeroes, defeatedMonsters);
            GameUI newGame = new GameUI(battle);


            //GAME EXECUTION
            //should this run inside a while loop, while the battle is not over?
            //StartBattle() calls StartIndividualTurn() on the first character 
            battle.StartBattle(battle);

            Application.Run(newGame);
            //APPLICATION.RUN STARTS THE GAMEUI WINDOW
            //button clicks happen after the window is already running...
            //so SubmitPlayerAction() and CompleteTurn() methods should be called
            //after Application.Run


            if (battle.IsOver)
            {
                //battle is over.
                //unsubscribe GameUI's event handler HandleCharacterTurnChanged() from the
                //old battle object's CharacterTurnChanged event.
                newGame.UnsubscribeBattle();
            }
            //Note: UnsubscribeBattle() should also be called right before assigning a replacement _battle
            //at the start of a new battle round.

        }



    }
}
    
