using System;
namespace UncodedOne_Second_Try_With_Interfaces
{
    //INTERFACE DEFINITION
    //the responsibility of this Interface is to define and execute attacks.
    public interface IAttack
    {
        //members of an Interface are PUBLIC and ABSTRACT.
        //since the Interface is abstract, there isn't any constructor.

        //properties
        string AttackName { get; }

        //methods
        AttackData Create(); //there's a variable output for Create method depending on the attack.
                             //AttackData DefaultData { get; } //this is the contract. No implementation within interface.
    }

    //FIRST IMPLEMENTATION of IAttack
    //need to provide an implementation for AttackName by providing a body for its get accessor method.
    public class Punch : IAttack
    {
        //fields
        //properties
        public string AttackName
        {
            get
            { return "PUNCH"; }
        }

        //constructor (created by default by compiler)
   
        //methods
        //provide an implementation for the Create() method.
        public AttackData Create()
        {
            //create a new AttackData object with DamageDealt = 1 for a Punch.
            return new AttackData(1);
        }
    }

    //SECOND IMPLEMENTATION of IAttack 
    //need to provide an implementation for AttackName by providing a body its get accessor method.
    public class BoneCrunch : IAttack
    {
        //fields
        //since BoneCrunch deals a random amount of damage, create a field that stores a private Random object.
        private Random _random = new Random();

        //properties
        public string AttackName
        {
            get
            { return "BONE CRUNCH"; }
        }

        //constructor (created by default by compiler)
 
        //methods
        //provide an implementation for the Create() method.
        public AttackData Create()
        {
            //create a new AttackData object with DamageDealt of 0 or 1 randomly for a Bone Crunch.
            return new AttackData(_random.Next(2));
        }
    }

    //THIRD IMPLEMENTATION OF IAttack
    //need to provide an implementation for AttackName by providing a body for its get accessor method.
    public class Unraveling : IAttack
    {
        //fields
        //since Unraveling deals a random amount of damage, create a field that stores a private Random object.
        private Random _random = new Random();

        //properties
        public string AttackName
        {
            get
            {
                return "UNRAVELING";
            }
        }
        //constructor (created by default by compiler)
    
        //methods
        //provide an implementation for the Create() method
        public AttackData Create()
        {
            //create a new AttackData object with DamageDealt of 0, 1, or 2 randomly for an Unraveling.
            return new AttackData(_random.Next(3));
        }
    }

    //FOURTH IMPLEMENTATION OF IAttack
    public class Slash : IAttack
    {
        //fields
        //properties
        public string AttackName
        {
            get
            {
                return "SLASH";
            }
        }

        //constructor
        //methods
        //provide an implementation for the Create() method
        public AttackData Create()
        {
            //create a new AttackData object with DamageDealt of 2 for Slash attack.
            return new AttackData(2);
        }
    }

    //FIFTH IMPLEMENTATION of IAttack
    public class Stab : IAttack
    {
        //fields
        //properties
        public string AttackName
        {
            get
            {
                return "STAB";
            }
        }
        //constructor
        //methods
        public AttackData Create()
        {
            //create a new AttackData object with DamageDealt of 1 every time for Stab attack.
            return new AttackData(1);
        }
    }

}

