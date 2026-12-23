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
            IPlayer player2 = new ComputerPlayer();

            //create your parties and add characters
            Party heroes = new Party();
            heroes.Characters.Add(new TrueProgrammer("BRIAN", null));
            heroes.Characters.Add(new Skeleton(null));
            Party monsters = new Party();
            monsters.Characters.Add(new Skeleton(null));

            Battle battle = new Battle(player1, player2, heroes, monsters);

            Application.Run(new GameUI(battle));
            battle.RunBattle();
            

        }

    }
}