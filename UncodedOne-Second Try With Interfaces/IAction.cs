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
        //events
        public event Action? CharacterDidNothing;

        //constructor (created by default by compiler)
   
        //methods
        //DoNothingAction class must define the bodies of the IAction's members, aka their implementations.
        public void PerformAction(Battle battle, Character character)
        {
            //NEW CODE WRITTEN 1/1/2027
            //FIRES the event of the character doing nothing
            CharacterDidNothing?.Invoke();

            //Console.WriteLine($"{character.CharacterName} did NOTHING");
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

        //events 

        //NEW CODE WRITTEN 1/2/2027
        public event Action<Character>? CharacterDefeated;

        //NEW CODE WRITTEN 12/28/2026
        public event Action<Character, AttackData> CharacterUsedStandardAttack;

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

            //NEW CODE WRITTEN 1/1/2027
            //FIRES the event of character using his standard attack
            CharacterUsedStandardAttack?.Invoke(_target, data);


            //if character has no gear equipped, print the standard attack name to console
            //Console.WriteLine($"{character.CharacterName} used {_attack.AttackName} on {_target.CharacterName}");
            //Console.WriteLine($"{character.StandardAttack.AttackName} dealt {data.DamageDealt} damage to {_target.CharacterName}");
            //Console.WriteLine($"{_target.CharacterName} is now at {_target.CurrentHitPoints}/{_target.MaxHitPoints} HP.");

            //NEW CODE WRITTEN 1/2/2027
            //FIRES the event of the character being defeated if that is the case
            CharacterDefeated?.Invoke(_target);

            battle.MoveDeadCharacterToDefeatedParty(_target);
            

            //display text to illustrate character being removed from game.
            //Console.WriteLine($"{_target.CharacterName} has been defeated!");
            //Console.WriteLine();  
        }
    }

    //THIRD IMPLEMENTATION of IAction
    //EquipAction class must define the bodies of IAction's members, aka their implementations.
    //EquipAction knows what gear is being equipped.
    public class EquipGearAction : IAction
    {
        //fields
        //properties
        //events

        //NEW CODE WRITTEN 12/28/2026
        //this event captures when a character fails to equip gear b/c they have none in their gearCollection
        public event Action? CharacterFailedGearEquip;

        //this event captures when a character tries to equip gear when they already have gear equipped,
        //that gear gets moved to their party's inventory
        public event Action? CharacterGearMovedToInventory;

        //this event captures when a character successfully equips gear from their party's collection
        public event Action? CharacterGearEquipped;

        //constructor
        //methods

        //NEW CODE WRITTEN 12/28/26
        //Gemini AI re-wrote this PerformAction to cover all equipping scenarios.
        public void PerformAction(Battle battle, Character character)
        {
            var gearCollection = battle.GetPartyFor(character).GearCollection;

            if (gearCollection.Count == 0)
            {
                //this is the case where any character who already has gear equipped at the start
                //of its turn, and no gear in its party's collection.
                //when it clicks the Equip Button, to have unequip and move that equipped gear
                //back to its party's shared gear collection.
                if (character.EquippedGear != null)
                {
                    var unequippedGear = character.EquippedGear;
                    gearCollection.Add(unequippedGear);
                    character.EquippedGear = null;

                    //UI displays: "moved GearName to inventory."
                    CharacterGearMovedToInventory?.Invoke();
                    return;
                }
                //this is the case where no gear is available.
                //UI displays "CharacterName tried to equip gear, but no gear is available."
                CharacterFailedGearEquip?.Invoke();
                return;
            }

            var nextGear = gearCollection[0];
            gearCollection.RemoveAt(0);

            if (character.EquippedGear != null)
            {
                var previousGear = character.EquippedGear;
                gearCollection.Add(previousGear);
                CharacterGearMovedToInventory?.Invoke();
            }

            character.EquippedGear = nextGear;

            //this is the case where character successfully equips gear
            //UI displays "CharacterName equipped GearName."
            if (character.EquippedGear != null)
            {
                CharacterGearEquipped?.Invoke();
            }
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
        //events
        //NEW CODE WRITTEN 1/1/2027
        public event Action<Character>? CharacterDefeated;

        //NEW CODE WRITTEN 12/29/2026
        //this event captures when a character uses an equipped gear's attack
        public event Action? CharacterUsedGearAttack;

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
                    //NEW CODE WRITTEN 12/29/2026
                    //FIRES the event of attacking with gear
                    CharacterUsedGearAttack?.Invoke();

                    //Console.WriteLine($"{character.CharacterName} used {_attack.AttackName} on {_target.CharacterName}");
                    //Console.WriteLine($"{_attack.AttackName} dealt {data.DamageDealt} damage to {_target.CharacterName}");
                    //Console.WriteLine($"{_target.CharacterName} is now at {_target.CurrentHitPoints}/{_target.MaxHitPoints} HP.");
                }

                //NEW CODE WRITTEN 1/1/2027
                //FIRE the event of a character being defeated (reduced to 0 CurrentHP)
                //the target is defeated, not the character making the gear attack
                CharacterDefeated?.Invoke(_target);

                //display text to illustrate character being removed from game.
                //Console.WriteLine($"{_target.CharacterName} has been defeated!");
                //Console.WriteLine();

                //NEW CODE WRITTEN 1/2/2027
                battle.MoveDeadCharacterToDefeatedParty(_target);
            }
        }
    }
}

