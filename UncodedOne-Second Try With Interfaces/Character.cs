using System;
namespace UncodedOne_Second_Try_With_Interfaces
{
    //BASE CLASS
    public abstract class Character
    {
        //fields
        //properties
        public bool IsTurn { get; set; }

        public bool IsAlive //not an abstract property because derived classes don't need to supply their own definitions for IsAlive.
        {
            get
            {
                //core logic that checks if the character's currrentHP is greater than zero.
                //if currentHP >= 1, evaluates to true, if currentHP <= 0, evaluates to false.
                return CurrentHitPoints > 0;
            }
        }
        public abstract int MinHitPoints { get; set; }
        public abstract int MaxHitPoints { get; }
        public int CurrentHitPoints { get; set; }

        //the next line stablishes a template. It ensures that every specific type of Character
        //in the game will have a designated StandardAttack that can be retrieved, but the specific nature
        //of that attack is left up to the individual character classes to define.
        public abstract IAttack StandardAttack { get; }
        public abstract string CharacterName { get; }

        //put Gear in base class since ALL characters can equip gear.
        //Equipped Gear property doesn't need to be abstract b/c derived classes don't have their own implementation.
        public Gear ?EquippedGear { get; set; } //this is a contract, meaning you need to add an implementation under derived classes

        //constructor (created by default)
       
        //methods
    }

    //DERIVED CLASS of Character
    public class UncodedOne : Character
    {
        //properties
        //what property definitions does this class need to supply?
        //MaxHitPoints and a StandardAttack
        public override int MinHitPoints { get; set; }

        public override int MaxHitPoints
        {
            get
            {
                return 15;
            }
        }

        public override IAttack StandardAttack
        {
            get
            {
                return new Unraveling();
            }
        }
        
        public override string CharacterName { get; }

        //constructor
        public UncodedOne()
        {
            MinHitPoints = 0;
            CurrentHitPoints = MaxHitPoints;
            CharacterName = "UNCODED ONE";
        }
    }


    //DERIVED CLASS of Character
    public class TrueProgrammer : Character
    {
        //this class inherits all members from base Character class except constructors
        //and can add more members of its own.

        //properties
        public override int MinHitPoints { get; set; }//auto property b/c no special logic needed in get/set accessors
        public override int MaxHitPoints
        {
            get
            {
                return 25;
            }
        }

        //the trueProgrammer has its own, unique standard attack.
        //here, the TrueProrammer class implements the IAttack interface through the latter's StandardAttack property.
        //remember - a class can have only one base class (here, Character), but can implement many Interfaces!
        public override IAttack StandardAttack
        {
            get
            {
                return new Punch();
            }
        }

        public override string CharacterName { get; }

        //constructor
        public TrueProgrammer(string characterName, Gear equippedGear)
        {
            EquippedGear = equippedGear;
            MinHitPoints = 0;
            CurrentHitPoints = MaxHitPoints;
            CharacterName = characterName;
        }
    }

    //DERIVED CLASS of Character
    public class Skeleton : Character
    {
        //this class inherits all members from base Character class except constructors
        //and can add more members of its own.

        //properties
        public override int MinHitPoints { get; set; }//auto property b/c no special logic needed in get/set accessors
        public override int MaxHitPoints
        {
            get
            { return 5; }
        }

        //the skeleton has its own, unique standard attack
        //here, the Skeleton class implements the IAttack interface through the latter's StandardAttack property.
        //remember - a class can have only one base class (here, Character), but can implement many Interfaces!
        public override IAttack StandardAttack
        {
            get
            {
                return new BoneCrunch();
            }
        }
        public override string CharacterName { get; }

        //constructor
        public Skeleton(Gear equippedGear)
        {
            EquippedGear = equippedGear;
            MinHitPoints = 0;
            CurrentHitPoints = MaxHitPoints;
            CharacterName = "SKELETON";
        }
    }
}

