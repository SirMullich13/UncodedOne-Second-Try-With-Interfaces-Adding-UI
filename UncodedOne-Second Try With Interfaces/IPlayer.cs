using System;
using System.Linq;
using System.Collections.Generic;
namespace UncodedOne_Second_Try_With_Interfaces
{
    //INTERFACE DEFINITION
    //the responsibility of this Interface is to build players.
    public interface IPlayer
    {
        //members of an Interface are PUBLIC and ABSTRACT.
        //since the Interface is abstract, there isn't any constructor.

        //properties
        //methods

        //given the battle's current state, the player chooses the action for each character.
        IAction ChooseAction(Battle battle, Character character);
    }

    //FIRST IMPLEMENTATION of IPlayer for COMPUTER PLAYER
    public class ComputerPlayer : IPlayer
    {
        //fields
        private Random _random = new Random();
        //properties
        //constructor (created by default by compiler)
      
        //ComputerPlayer class must define the bodies of the IPlayer's members, aka their implementation.
        //methods
        public IAction ChooseAction(Battle battle, Character character)
        {
            //List<Gear> gear = battle.FindGearFor(character);

            //generate a random number, 0 or 1 with equal probability (50% for each).
            int randomNumber = _random.Next(2);

            //computer player should choose to equip gear. Equip takes ONE TURN to complete.
            //if a character does not already have gear equipped, and there is gear in the character's party's
            //inventory, it should choose the equip action 50% of the time.
            if (character.EquippedGear == null && battle.GetPartyFor(character).GearCollection.Count > 0
                && randomNumber == 0)
            {
                return new EquipGearAction();
            }

            //computer player should prefer the attack provided by equipped gear when one is available.
            //gear-based attacks are typically stronger.
            else if (character.EquippedGear != null)
            {
                return new AttackAction(character.EquippedGear.GearAttack, battle.GetEnemyPartyFor(character).Characters[0]);
            }

            else
            {
                //the target of the attack will be the enemy party's first character for now.
                //line below never executes if line return new EquipAction() above executes
                return new AttackAction(character.StandardAttack, battle.GetEnemyPartyFor(character).Characters[0]); 
            }   
        }
    }

    //SECOND IMPLEMENTATION of IPlayer for HUMAN PLAYER
    //Human player should control all characters in the heroes party.
    public class HumanPlayer : IPlayer
    {
        //properties

        //constructor (created by default by compiler)
    
        //methods
        public IAction ChooseAction(Battle battle, Character character)
        {
            //store the list of menu items
            List<MenuItem> menuItems = CreateMenuItems(battle, character);

            //the method body has logic to iterate through the menuItem instances 
            //and display them with a number.
            for (int i = 0; i < menuItems.Count; i++)
            {
                Console.WriteLine($"{i + 1} - {menuItems[i].Description}", menuItems[i].IsEnabled);
            }

            int menuIndex = CheckValidActionChoice(menuItems);

            //if the menuItem at this index is enabled, store its action to perform in the menu list.
            if (menuItems[menuIndex].IsEnabled)
                return menuItems[menuIndex].ActionToPerform;

            //if the menuItem at this index is disabled, store its action as do nothing.
            return new DoNothingAction();          
        }

        public int CheckValidActionChoice(List<MenuItem> menuItems)
        {
            while (true)
            {
                //ensure the player selects a valid action by pushing a valid key.
                Console.WriteLine("What do you want to do? ");
                string input = Console.ReadLine();
                int number = Convert.ToInt32(input);
                int menuIndex = Convert.ToInt32(input) - 1;

                //if the user doesn't push a numbered key corresponding to the amount of available menu options (1, 2, 3, etc),,
                //OR they type a zero or a negative number, ask them to choose again.
                if (number > menuItems.Count || number <= 0)
                {
                    Console.WriteLine("Invalid choice. Choose a number key on the keyboard (1, 2, 3, etc)");
                    continue;
                }
                else
                    return menuIndex;
            }
        }

        //this code creates a dynamic menu for a game character during their turn in battle,
        //offering the ability to attack an enemy (if one exists) or do nothing.
        //menu also displays list of equippable items.
        private List<MenuItem> CreateMenuItems(Battle battle, Character character)
        {
            Party currentParty = battle.GetPartyFor(character);
            Party otherParty = battle.GetEnemyPartyFor(character);

            List<MenuItem> menuItems = new List<MenuItem>();

            //if the player's enemy party is alive, create and enable a standard attack, and perform
            //the standard attack on the enemy party's (otherParty's) first character.
            if (otherParty.Characters.Count > 0)
                menuItems.Add(new MenuItem($"Standard Attack ({character.StandardAttack.AttackName})",
                    true, new AttackAction(character.StandardAttack, otherParty.Characters[0])));

            //or the player's current party is alive, create new menu item with a standard attack, that is disabled and
            //with no action to perform.
            else
                menuItems.Add(new MenuItem($"Standard Attack ({character.StandardAttack.AttackName})",
                       false, null));

            //otherwise (the player's current party or the enemy party is alive), enable and perform a do nothing action.
            menuItems.Add(new MenuItem("Do Nothing", true, new DoNothingAction()));


            //give human player the menu option to equip gear. If there is more than one gear to equip,
            //allow player to choose from all available options.
            //create a loop to run through all possible gear items that are equippable.
            foreach (Gear gear in currentParty.GearCollection)
            {
                //add a new menuItem entry to the list of menuItems
                //e.g. when human player presses 3 on keyboard for sword, they equip it.
                menuItems.Add(new MenuItem($"Equip {gear.GearName}", true, new EquipGearAction()));

                //don't print duplicates of the same gear item.
                //i.e. if there are two daggers in GearCollection, only print one line for "Equip Dagger".
                //if the GearCollection does NOT contain this gear, add it.

                //deduplicate by name
                //uniqueMenuItemsByDescription will contain the first 'StandardAttack.AttackName' instance,
                //the first 'Sword' instance and the first 'Do Nothing' instance. 
                List<MenuItem> uniqueMenuItemsByDescription = menuItems.DistinctBy(m => m.Description).ToList();
                menuItems = uniqueMenuItemsByDescription;

                //otherwise, do not add this menu item
            }

            //if gear is equipped, the human player should be able to pick either the standard attack
            //or the gear-based attack.
            if (character.EquippedGear != null)
            {
                //give human player the menu option to use a gear-based attack.
                menuItems.Add(new MenuItem($"Use {character.EquippedGear.GearName} to " +
                    $"{character.EquippedGear.GearAttack.AttackName}", true,
                    new GearBasedAttackAction(character.EquippedGear.GearAttack, battle.GetEnemyPartyFor(character).Characters[0])));
            }

            //ALL menu items
            return menuItems;
        }
    }
}

