// See https://aka.ms/new-console-template for more information
using System;
using UncodedOne_Second_Try_With_Interfaces;

//Console.WriteLine("Hello, World!");

//identical to being in internal class Program w/out using top level statements.
{
    //GAME SETUP
    //TESTING LOADING FROM FILE
    FileUtilities loadGame = new FileUtilities();
    List<Party> monsterParties = new List<Party>();

    //monsterParties holds the list of parties from the CSV file.
    monsterParties = loadGame.LoadMonsterBattle1File();

    //now call the PrintMonsterBattle method
    loadGame.PrintMonsterBattle1(monsterParties);


    Console.Title = "Monster Battle"; //set the console title bar
    Console.Beep();

    //check for valid input for user's name
    //name can't be blank 
    string CheckForValidInput()
    {
        while (true)
        {
            Console.Write("Adventurer, what is your name? ");
            string input = Console.ReadLine();

            if (input == "")
            {
                Console.WriteLine("Invalid choice. Choose a different name");
                Console.WriteLine();
                continue;
            }
            else
                return input;
        }
    }
    string name = CheckForValidInput().ToUpper();

    Console.WriteLine();

    //ask the user for their input
    Console.WriteLine("What mode do you want to play? ");
    Console.WriteLine("1 - Human    vs.    Human");
    Console.WriteLine("2 - Human    vs.    Computer");
    Console.WriteLine("3 - Computer vs.    Computer");
    string input = Console.ReadLine();
    int choice = Convert.ToInt32(input);

    //create two empty players. based on their choice of gameplay mode, load the list
    //of menu items. Then enable (bool) the chosen menu item.
    IPlayer player1;
    IPlayer player2;

    //choose gameplay mode for player1
    if (choice == 1 || choice == 2)
        player1 = new HumanPlayer();
    else
        player1 = new ComputerPlayer();

    //choose gameplay mode for player2
    if (choice == 1)
        player2 = new HumanPlayer();
    else
        player2 = new ComputerPlayer();

    //True Programmer starts game with a Sword equipped.
    TrueProgrammer trueProgrammer = new TrueProgrammer(name, null);
    /*
    IPlayer humanPlayer1 = new HumanPlayer(); //create first human player
    IPlayer humanPlayer2 = new HumanPlayer(); //create second human player
    IPlayer computerPlayer1 = new ComputerPlayer();
    IPlayer computerPlayer2 = new ComputerPlayer();
    */

    Party heroes = new Party(); //heroes party is controlled by player 1
    heroes.Characters.Add(trueProgrammer);
    //start the first battle's skeleton with a Dagger equipped.
    heroes.Characters.Add(new Skeleton(null));

    //ORIGINAL WORKING CODE 
    //Party[] monsterParties = new Party[] { CreateMonstersForBattle1(), CreateMonstersForBattle2(), CreateMonstersForBattle3() };

    //TESTING LOADING FROM FILE

    //Party[] monsterParties = new Party[] { monsterParty1, CreateMonstersForBattle2(), CreateMonstersForBattle3() };


    //starting game by adding a Sword to the heroes party in index 0 of GearCollection list.
    heroes.GearCollection.Add(new Sword());

    //TESTING CONSOLE OUTPUT
    /*
    Console.WriteLine($"UNCODED ONE");
    Console.WriteLine($"Name: {uncodedOne.CharacterName}");
    Console.WriteLine($"Standard Attack: {uncodedOne.StandardAttack.AttackName}");
    Console.WriteLine($"Uncoded One Min HP: {uncodedOne.MinHitPoints}");
    Console.WriteLine($"Uncoded One Max HP: {uncodedOne.MaxHitPoints}");
    Console.WriteLine($"Uncoded One Current HP: {uncodedOne.CurrentHitPoints}");
    Console.WriteLine();
    
    Console.WriteLine($"HEROES PARTY");
    Console.WriteLine($"True Programmer Min HP: {trueProgrammer.MinHitPoints}");
    Console.WriteLine($"True Programmer Max HP: {trueProgrammer.MaxHitPoints}");
    Console.WriteLine($"True Programmer Current HP: {trueProgrammer.CurrentHitPoints}");
    Console.WriteLine($"Skeleton hero party Min HP: {heroes.Characters[1].MinHitPoints}");
    Console.WriteLine($"Skeleton hero party Max HP: {heroes.Characters[1].MaxHitPoints}");
    Console.WriteLine($"Skeleton hero party Current HP: {heroes.Characters[1].CurrentHitPoints}");
    Console.WriteLine();

    Console.WriteLine($"MONSTERS FIRST PARTY");
    Console.WriteLine($"Skeleton Min HP: {monsterParties[0].Characters[0].MinHitPoints}");
    Console.WriteLine($"Skeleton Max HP: {monsterParties[0].Characters[0].MaxHitPoints}");
    Console.WriteLine($"Skeleton Current HP: {monsterParties[0].Characters[0].CurrentHitPoints}");
    Console.WriteLine();

    Console.WriteLine($"MONSTERS SECOND PARTY");
    Console.WriteLine($"first Skeleton");
    Console.WriteLine($"Skeleton monsters Min HP: {monsterParties[1].Characters[0].MinHitPoints}");
    Console.WriteLine($"Skeleton monsters Max HP: {monsterParties[1].Characters[0].MaxHitPoints}");
    Console.WriteLine($"Skeleton monsters Current HP: {monsterParties[1].Characters[0].CurrentHitPoints}");
    Console.WriteLine($"second Skeleton");
    Console.WriteLine($"Skeleton monsters Min HP: {monsterParties[1].Characters[1].MinHitPoints}");
    Console.WriteLine($"Skeleton monsters Max HP: {monsterParties[1].Characters[1].MaxHitPoints}");
    Console.WriteLine($"Skeleton monsters Current HP: {monsterParties[1].Characters[1].CurrentHitPoints}");
    Console.WriteLine();
    */

    //GAME LOOP for Battle Series
    for (int battleNumber = 0; battleNumber < monsterParties.Count; battleNumber++)
    {
        //make the monster party assigned to the first party in monsterParties array.
        Party monsters = monsterParties[battleNumber]; //set the current monster party to the iterator battleNumber.

        heroes.Player = player1; //assign heroes player to player1 if user chose gameplay mode 1 or 2 (but no 3).
        monsters.Player = player2; //assign monsters player to player2 if user chose gameplay mode 2 or 3 (but not 1).

        //Battle battle = new Battle(player1, player2, heroes, monsters); //create a new Battle object w/heroes and the current monster party.

        //create a new UberConsole
        UberConsole uberConsole = new UberConsole();

        //THIS LINE HAS TO NOT RUN TO AVOID A CONTINUOUS LOOP IN MY PROGRAM
        //battle.RunBattle();

        //display text in red when a new wave of monsters appears.
        if (battleNumber < monsterParties.Count - 1)
            uberConsole.HighlightNewMonsterWave();

        if (heroes.Characters.Count == 0) //if heroes characters are all dead, battle is lost, end game. 
            break;
    }

    //GAME OVER logic
    //the battle is over. Display a message to the winning party.
    if (heroes.Characters.Count > 0) //heroes win
        Console.WriteLine($"The heroes win. The Uncoded One was defeated!");
    else  //monsters win
        Console.WriteLine($"The heroes lose. The Uncoded One's forces have prevailed...");
    Console.WriteLine();
    Console.WriteLine("Game over.");

    Party CreateMonstersForBattle1()
    {
        Party monsters = new Party();
        //the first battle's skeleton starts with a dagger equipped (he was ready for battle).
        monsters.Characters.Add(new Skeleton(new Dagger()));
        return monsters;
    }

    Party CreateMonstersForBattle2()
    {
        Party monsters = new Party();
        monsters.Characters.Add(new Skeleton(null));
        monsters.Characters.Add(new Skeleton(null));
        //put two Daggers in this party's inventory for the second battle.
        //both skeletons will be able to equip a dagger, but will have to equip it first (they were less prepared).
        monsters.GearCollection.Add(new Dagger()); //first dagger
        monsters.GearCollection.Add(new Dagger()); //second dagger
        return monsters;
    }

    Party CreateMonstersForBattle3()
    {
        Party monsters = new Party();
        monsters.Characters.Add(new UncodedOne());
        return monsters;
    }
}





