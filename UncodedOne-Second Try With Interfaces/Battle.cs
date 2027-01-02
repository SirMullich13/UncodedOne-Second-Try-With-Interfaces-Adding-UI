// See https://aka.ms/new-console-template for more information
using System.ComponentModel.Design;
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
        set
        {
           
        }

    }

    //NEW CODE WRITTEN 1/1/2027
    public Party DefeatedHeroes { get; }
    public Party DefeatedMonsters { get; }


    public IPlayer Player1 { get; }
    public IPlayer Player2 { get; }
    public Party Heroes { get; }
    public Party Monsters { get; }
    public List<Party> Parties { get; set; }


    //NEW CODE WRITTEN 12/23/2026
    //new property for UI to work:
    //tracks who the current character it is that is acting.
    //restrict writes to this property to inside the Battle class only by making its setter private.
    public Character CurrentCharacter { get; private set; }

    //events
    //NEW CODE WRITTEN 12/30/2026
    public event Action<Battle> HeroesWon;
    public event Action<Battle> MonstersWon;


    //this is an event with a parameter, which is why <Character> is written below.
    //not all events need parameters, and most use a pre-defined delegate type like
    //Action, which has no parameters.
    //but events can supply data as arguments to their listeners by using a delegate type that
    //includes parameters, like below. Where the delegate type is Action and the paramenter is Character.
    public event Action? CharacterTurnChanged;

    //NEW CODE WRITTEN 12/26/2026
    //A WinForms Button.Click event uses the EventHandler delegate type for a Button.Click event.
    //public event EventHandler? AttackButtonClicked;
    //public event EventHandler? DoNothingButtonClicked;
    //public event EventHandler? EquipGearButtonClicked;
    //public event EventHandler? GearBasedAttackButtonClicked;

    //NEW CODE WRITTEN 12/27/2026
    //refactoring events to use a parameter of type enumeration to capture all 4 button types above.
    public event Action<ButtonActionType> ButtonClicked;

    //constructor
    public Battle(IPlayer player1, IPlayer player2, Party heroes, Party monsters, Party defeatedHeroes, Party defeatedMonsters)
    {
        Player1 = player1;
        Player2 = player2;
        Heroes = heroes;
        Monsters = monsters;

        //NEW CODE WRITTEN 1/1/2027
        DefeatedHeroes = defeatedHeroes;
        DefeatedMonsters = defeatedMonsters;

        Parties = new List<Party> { Heroes, Monsters, DefeatedHeroes, DefeatedMonsters };     
    }

    //LOOP FOR BATTLES
    //methods

    //NEW CODE WRITTEN 12/23/2026
    //goal: break RunBattle() method into smaller methods responsible for managing individual turns
    //rather than continuously executing the entire battle.
    //STEPS:
    //start battle and select first character. Done by StartBattle()
    //start turn. Done by StartInvidualTurn()
    //announces whose turn it is. Done by HandleCharacterTurnChanged() in GameUI class.

    //define a button handler, HandleButtonClicked() in GameUI class (Separation of Concerns principle).
    //define a method that listens to and returns which button the human player clicked - DONE (HandleButtonClicked)
    //define a separate method in Battle that RECEIVES the choice of button the player clicked
    //and FIRES the corresponding event - DONE (SubmitPlayerAction)
    //handler performs chosen action, then main method requests turn completion.
    //completes turn should be separate method - DONE (CompleteTurn)
    //advance to the next character's turn - Done (AdvanceTurn)


    //NEW CODE WRITTEN 1/2/2027
    //check if a if the character having the actioned performed on them (the target) character is dead.
    //If so, add them to their defeated party List, and remove them from the game.
    public void MoveDeadCharacterToDefeatedParty(Character targetCharacter)
    {
        if (!targetCharacter.IsAlive)
        {
            //NEW CODE WRITTEN 1/1/2027
            //if the dead Character is in Heroes party, add them to the DefeatedHeroes Party
            //get the target's party and remove the target from that party's list of characters.
            //Remove method modifies the target's Party List of characters collection.
            //specifically the Remove method changes the target's List<Characters> Count from 2 to 1.
            //and the target's Party has the Character formerly at index 1 moves to index 0.
            if (GetPartyFor(targetCharacter) == Heroes)
            {
                DefeatedHeroes.Characters.Add(targetCharacter);
            }
            //otherwise add the dead Character to the DefeatedMonsters Party
            else DefeatedMonsters.Characters.Add(targetCharacter);

            //get the target's party and remove the target from that party's list of characters.
            //you remove a Character at index 0 with Remove(item), the Character item formerly at index 1
            //shifts left to index 0, and the List<Characters> Count drops from 2 to 1.
            GetPartyFor(targetCharacter).Characters.Remove(targetCharacter);
        }
    }


    //Gemini AI wrote AdvanceTurn method below
    public void AdvanceTurn(Character currentCharacter)
    {
        if (currentCharacter != null)
        {
            currentCharacter.IsTurn = false;
        }

        Party currentParty = GetPartyFor(currentCharacter);
        int index = currentParty.Characters.IndexOf(currentCharacter);

        Character nextCharacter;
        if (index >= 0 && index + 1 < currentParty.Characters.Count)
        {
            nextCharacter = currentParty.Characters[index + 1];
        }
        else
        {
            Party nextParty = currentParty == Heroes ? Monsters : Heroes;

            if (nextParty.Characters.Count == 0) return;
            nextCharacter = nextParty.Characters[0];
        }
        //Sets CurrentCharacter, IsTurn, and fires CharacterTurnChanged
        StartIndividualTurn(nextCharacter); 
    }

    public void SubmitPlayerAction(ButtonActionType lastButtonClicked, Battle battle)
    {
        //FIRES the event (whichever event is the last one stored in the _lastButtonClicked field in GameUI.
        ButtonClicked?.Invoke(lastButtonClicked);

        CompleteTurn(battle);
    }

    public void StartIndividualTurn(Character currentCharacter)
    {
        //check if currentCharacter is null. If it's not null, make it their turn.
        if (currentCharacter == null)
        {
            return;
        }

        //assign the passed in character to the CurrentCharacter property.
        //this means store the supplied character in the battle's CurrentCharacter property.
        CurrentCharacter = currentCharacter;

        CurrentCharacter.IsTurn = true;

        //FIRES the event of the characters turn changing
        //? ensures there's an actual character and not null. Stops a null exception.
        //if there is a character, it makes it the firstCharacter
        CharacterTurnChanged?.Invoke();
    }

    //NEW CODE WRITTEN 12/26/2026
    public void StartBattle(Battle battle)
    {
        var firstCharacter = GetStartingCharacter();

        //check for battle being over. if it is, return out of the method. If not, start battle.
        if (battle.IsOver)
        {
            return;
        }
        //check that result - make sure firstCharacter is not null
        if (firstCharacter == null)
        {
            return;
        }

        StartIndividualTurn(firstCharacter);
    }

    //this method selects who goes first
    public Character? GetStartingCharacter() //stops null exceptions with Character?
    {
        //return first hero
        return Heroes.Characters[0];
    }

    //this method completes a given character's turn
    public void CompleteTurn(Battle battle)
    {
        //FIRES the event of the player clicking the Attack button
        //because the Button.Click event is of type EventHandler, when we Invoke the
        //AttackButtonClicked event, we must provide two arguments, since EventHandler delegate
        //types take two parameters.
        //supply this (i.e. this battle object which is the sender to the GameUI)
        //and EventArgs.Empty as argument. EventArgs.Empty is almost meaningless on its own,
        //it just means there is no additional event data to be invoked.
        /*
        AttackButtonClicked?.Invoke(this, EventArgs.Empty);
        //FIRES the event of the player clicking the DoNothing button
        DoNothingButtonClicked?.Invoke(this, EventArgs.Empty);

        //FIRES the event of player clicking the EquipGear button
        EquipGearButtonClicked?.Invoke(this, EventArgs.Empty);

        //FIRES the event of Gear Based Attack button being clicked
        GearBasedAttackButtonClicked?.Invoke(this, EventArgs.Empty);
        */

        //change it to no longer this character's turn
        battle.CurrentCharacter.IsTurn = false;

        if (battle.IsOver)
        {
            return;
        }

        //NEW CODE WRITTEN 12/30/2026
        //method that should end battle if the last Attack button click killed the last living character
        //in the CurrentCharacter's enemy Party.
        //battle.CheckBattleIsOver(battle);

        AdvanceTurn(CurrentCharacter);
    }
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
                    
                    party.Player.ChooseAction(this, character).PerformAction(this, character);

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





