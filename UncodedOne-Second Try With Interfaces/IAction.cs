using System;
using System.Linq;
namespace UncodedOne_Second_Try_With_Interfaces
{
    //INTERFACE DEFINITION
    //the responsibility of this Interface is to define and perform actions.
    public interface IAction
    {
        //members of an Interface are PUBLIC and ABSTRACT.
        //since the Interface is abstract, there isn't any constructor.

        //fields
        //properties
        //methods
        void PerformAction(Battle battle, Character character);
    }

    //FIRST IMPLEMENTATION of IAction
    public class DoNothingAction : IAction
    {
        //properties
        //constructor (created by default by compiler)
   
        //methods
        //DoNothingAction class must define the bodies of the IAction's members, aka their implementations.
        public void PerformAction(Battle battle, Character character)
        {
            Console.WriteLine($"{character.CharacterName} did NOTHING");
        }
    }

    //SECOND IMPLEMENTATION of IAction
    //AttackAction class must define the bodies of the IAction's members, aka their implementations.
    public class AttackAction : IAction
    {
        //fields
        //AttackAction class must encapsulate and protect its own data (which attack and which target).
        private IAttack _attack;
        private Character _target;

        //properties
        public int AttackDamage { get; }

        //constructor
        //when you create a new AttackAction object, you need to provide its attack and target.
        public AttackAction(IAttack attack, Character target)
        {
            _attack = attack;
            _target = target;
        }

        //methods
        public void PerformAction(Battle battle, Character character)
        {
            //the AttackAction should ask the AttackData to determine how much damage it caused this time.
            AttackData data = _attack.Create();

            //reduce the target's HP by the amount of data (local variable above)
            _target.CurrentHitPoints = _target.CurrentHitPoints - data.DamageDealt;

            //if character has no gear equipped, print the standard attack name to console
            Console.WriteLine($"{character.CharacterName} used {_attack.AttackName} on {_target.CharacterName}");
            Console.WriteLine($"{character.StandardAttack.AttackName} dealt {data.DamageDealt} damage to {_target.CharacterName}");
            Console.WriteLine($"{_target.CharacterName} is now at {_target.CurrentHitPoints}/{_target.MaxHitPoints} HP.");

            //if character is dead, remove them from the game.
            if (!_target.IsAlive)
            {
                //get the target's party and remove the target from that party's list of characters.
                battle.GetPartyFor(_target).Characters.Remove(_target);

                //display text to illustrate character being removed from game.
                Console.WriteLine($"{_target.CharacterName} has been defeated!");
                Console.WriteLine();
            }
        }
    }

    //THIRD IMPLEMENTATION of IAction
    //EquipAction class must define the bodies of IAction's members, aka their implementations.
    //EquipAction knows what gear is being equipped.

    public class EquipGearAction : IAction
    {
        //fields
        //properties
        //constructor
        //methods
        public void PerformAction(Battle battle, Character character)
        {
            //perform an EQUIP action.
            //this action moves the gear FROM the Party's inventory (GearCollection) TO the Character (EquippedGear).
            //assign this character's EquippedGear to the first item in the current Party's GearCollection.

            //A Sword is at index 0 of heroes GearCollection to start the game.

      
            //if a character equips gear but already has something equipped, the previously equipped gear
            //should move back to the party's shared inventory.
            if (character.EquippedGear != null) //check if gear is already equipped
            {
                //add the equipped gear back to the party's shared inventory
                battle.GetPartyFor(character).GearCollection[0] = character.EquippedGear;
                Console.WriteLine($"Moved {character.EquippedGear.GearName} to inventory");

                //set the character's equipped gear to null (default value for a user defined reference type).
                character.EquippedGear = null;
            }
            //equip the gear (regardless of prior equipped gear state).
            character.EquippedGear = battle.GetPartyFor(character).GearCollection[0];

            //remove the gear the character just equipped from the party's GearCollection (so other characters in that
            //party cannot incorrectly equip the same gear item
            battle.GetPartyFor(character).GearCollection.Remove(character.EquippedGear);


            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"{character.CharacterName} equipped {character.EquippedGear.GearName}.");
            Console.WriteLine($"{character.CharacterName} can now " +
                $"{character.EquippedGear.GearAttack.AttackName} with {character.EquippedGear.GearName}!");
            Console.ForegroundColor = ConsoleColor.White;
        }
    }

    //FOURTH IMPLEMENTATION of IAction
    //GearBasedAttackAction class must define the bodies of IAction's members, aka their implementations.
    //GearBasedAttackAction only works if gear is equipped on the character taking the action.
    public class GearBasedAttackAction : IAction
    {
        //fields
        private IAttack _attack;
        private Character _target;

        //properties
        //constructor
        //when you create a new GearBasedAttackAction object, you need to provide its attack and target.
        public GearBasedAttackAction(IAttack attack, Character target)
        {
            _attack = attack;
            _target = target;
        }

        //methods
        public void PerformAction(Battle battle, Character character)
        {
            //if the character has gear equipped, use the gear's standard attack on the first character in enemy party.
            if (character.EquippedGear != null)
            {
                //the GearBasedAttackAction should ask the AttackData to determine how much damage it caused this time.
                AttackData data = _attack.Create();

                //reduce the target's HP by the amount of data (local variable above)
                _target.CurrentHitPoints = _target.CurrentHitPoints - data.DamageDealt;


                //if character has gear equipped, use the gear's name to print to console
                if (character.EquippedGear != null)
                {
                    Console.WriteLine($"{character.CharacterName} used {_attack.AttackName} on {_target.CharacterName}");
                    Console.WriteLine($"{_attack.AttackName} dealt {data.DamageDealt} damage to {_target.CharacterName}");
                    Console.WriteLine($"{_target.CharacterName} is now at {_target.CurrentHitPoints}/{_target.MaxHitPoints} HP.");
                }

                //if character is dead, remove them from the game.
                if (!_target.IsAlive)
                {
                    //get the target's party and remove the target from that party's list of characters.
                    battle.GetPartyFor(_target).Characters.Remove(_target);

                    //display text to illustrate character being removed from game.
                    Console.WriteLine($"{_target.CharacterName} has been defeated!");
                    Console.WriteLine();
                }
            }
        }
    }
}

