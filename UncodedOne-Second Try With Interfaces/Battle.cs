// See https://aka.ms/new-console-template for more information
using UncodedOne_Second_Try_With_Interfaces;

public class Battle
{
    //fields

    //properties
    public bool IsOver
    {
        get
        {
            //core logic that checks if the either party has no more living characters (b/c they've been removed)
            //if either party has 0 characters, evaluates to true. If not, evaluate to false;
            return Heroes.Characters.Count == 0 || Monsters.Characters.Count == 0;
        }
    }
    public IPlayer Player1 { get; }
    public IPlayer Player2 { get; }
    public Party Heroes { get; }
    public Party Monsters { get; }
    public List<Party> Parties { get; set; }

    //NEW PROPERTY FOR UI TO WORK:
    //this field tracks who the currentCharacter it is that is acting.
    public Character CurrentCharacter { get; set; }


    //constructor
    public Battle(IPlayer player1, IPlayer player2, Party heroes, Party monsters)
    {
        Player1 = player1;
        Player2 = player2;
        Heroes = heroes;
        Monsters = monsters;
        Parties = new List<Party> { Heroes, Monsters };

        CurrentCharacter = Heroes.Characters[0];
    }

    //LOOP FOR BATTLES
    //methods
    public void RunBattle() 
    {
        while (!IsOver)
        {
            foreach (Party party in new [] { Heroes, Monsters}) //each loop iteration is a party's ROUND.
            {
                foreach (Character character in party.Characters) //each loop iteration is a character TURN.
                {
                    //track that it is this character's turn
                    character.IsTurn = true;

                    //this allows the GameUI class to know who the current character acting is.
                    CurrentCharacter = character;

                    //before a character gets their turn, display the overall status of the battle.

                    
                    //I always want the heroes battle status to print to console in the top left of the console
                    //with members of the Heroes party. I never want it to print monsters battle status in top left.              
                    /*
                    uberConsole.PrintHeroesBattleStatus(this);
                    uberConsole.PrintMonstersBattleStatus(this);
                    */
                    

                    Console.WriteLine();
                    Console.WriteLine($"It is {character.CharacterName}'s turn...");

                    //the player chooses its action for each character, given battle's current state.
                    //then performs the action by using its unique attack on the first character in the
                    //enemy hero's party (body of ChooseAction method has this logic).
                    //this (keyword) below refers to the current instance of a class or struct inside instance methods,
                    //constructors, properties, or indexers
                    //so below, this means an object of the current battle. this passes the current battle object
                    //into both ChooseAction and PerformAction so those methods can change the battle's current state.
                    
                    //party.Player.ChooseAction(this, character).PerformAction(this, character);


                    character.IsTurn = false;

                    if (IsOver) break;
                    Thread.Sleep(2500);
                }
                if (IsOver) break;   
            }
        }   
    }

    public List<Gear> FindGearFor(Character character)
    {
        return GetPartyFor(character).GearCollection;
    }

    public Party GetPartyFor(Character character)
    {
        if (Heroes.Characters.Contains(character))
            return Heroes;
        else
            return Monsters;
    }
    public Party GetEnemyPartyFor(Character character)
    {
        if (Heroes.Characters.Contains(character))
            return Monsters;
        else
            return Heroes;
    }
}





