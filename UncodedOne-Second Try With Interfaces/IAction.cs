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

        //NEW CODE WRITTEN 1/1/2027
        //events 
        public event Action<Character> CharacterUsedStandardAttack;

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
            //Console.WriteLine($"{character.CharacterName} used {_attack.AttackName} on {_target.CharacterName}");
            //Console.WriteLine($"{character.StandardAttack.AttackName} dealt {data.DamageDealt} damage to {_target.CharacterName}");
            //Console.WriteLine($"{_target.CharacterName} is now at {_target.CurrentHitPoints}/{_target.MaxHitPoints} HP.");

            //if character is dead, remove them from the game.
            //scenario 1 where the character at index 0 is killed and removed and the Party has one or more remaining living characters
            //NEW CODE WRITTEN 12/30/2026
            if (!_target.IsAlive )
            {
                //get the target's party and remove the target from that party's list of characters.
                //you remove a Character at index 0 with Remove(item), the Character item formerly at index 1
                //shifts left to index 0, and the List<Characters> Count drops from 2 to 1.
                battle.GetPartyFor(_target).Characters.Remove(_target);

                //display text to illustrate character being removed from game.
                //Console.WriteLine($"{_target.CharacterName} has been defeated!");
                //Console.WriteLine();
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
        //events
        //NEW CODE WRITTEN 12/28/2026
        //this event captures when a character fails to equip gear b/c they have none in their gearCollection
        public event Action<Character>? CharacterFailedGearEquip;

        //this event captures when a character tries to equip gear when they already have gear equipped,
        //that gear gets moved to their party's inventory
        public event Action<Character>? CharacterGearMovedToInventory;

        //this event captures when a character successfully equips gear from their party's collection
        public event Action<Character>? CharacterGearEquipped;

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
                    CharacterGearMovedToInventory?.Invoke(character);
                    return;
                }
                //this is the case where no gear is available.
                //UI displays "CharacterName tried to equip gear, but no gear is available."
                CharacterFailedGearEquip?.Invoke(character);
                return;
            }

            var nextGear = gearCollection[0];
            gearCollection.RemoveAt(0);

            if (character.EquippedGear != null)
            {
                var previousGear = character.EquippedGear;
                gearCollection.Add(previousGear);
                CharacterGearMovedToInventory?.Invoke(character);
            }

            character.EquippedGear = nextGear;

            //this is the case where character successfully equips gear
            //UI displays "CharacterName equipped GearName."
            if (character.EquippedGear != null)
            {
                CharacterGearEquipped?.Invoke(character);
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
        public event Action<Character>? CharacterDefeatedByGearAttack;

        //NEW CODE WRITTEN 12/29/2026
        //this event captures when a character uses an equipped gear's attack
        public event Action<Character>? CharacterUsedGearAttack;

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
                    CharacterUsedGearAttack?.Invoke(character);

                    //Console.WriteLine($"{character.CharacterName} used {_attack.AttackName} on {_target.CharacterName}");
                    //Console.WriteLine($"{_attack.AttackName} dealt {data.DamageDealt} damage to {_target.CharacterName}");
                    //Console.WriteLine($"{_target.CharacterName} is now at {_target.CurrentHitPoints}/{_target.MaxHitPoints} HP.");
                }

                //if character is dead, remove them from the game.
                if (!_target.IsAlive)
                {

                    //get the target's party and remove the target from that party's list of characters.
                    //Remove method modifies the target's Party List of characters collection.
                    //specifically the Remove method changes the target's List<Characters> Count from 2 to 1.
                    //and the target's Party has the Character formerly at index 1 moves to index 0.


                    //NEW CODE WRITTEN 1/1/2027
                    //if the dead Character is in Heroes party, add them to the DefeatedHeroes Party
                    if (battle.GetPartyFor(_target) == battle.Heroes)
                    {
                        battle.DefeatedHeroes.Characters.Add(_target);
                    }
                    //otherwise add the dead Character to the DefeatedMonsters Party
                    else battle.DefeatedMonsters.Characters.Add(_target);
                    

                    //remove the Character from their respective Party's collection
                    battle.GetPartyFor(_target).Characters.Remove(_target);
                    //now the hero Skeleton is at index 0...


                    //NEW CODE WRITTEN 1/1/2027
                    //FIRE the event of a character being defeated (reduced to 0 CurrentHP)
                    //the target is defeated, not the character making the gear attack
                    CharacterDefeatedByGearAttack?.Invoke(_target);


                    //display text to illustrate character being removed from game.
                    //Console.WriteLine($"{_target.CharacterName} has been defeated!");
                    //Console.WriteLine();
                }
            }
        }
    }
}

