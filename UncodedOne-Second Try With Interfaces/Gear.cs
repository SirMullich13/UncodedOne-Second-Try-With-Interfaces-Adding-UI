using System;
namespace UncodedOne_Second_Try_With_Interfaces
{
	//BASE CLASS
	public abstract class Gear
	{
        //fields
        //properties
        //making these properties setters private prevents other classes from changing their values.
        //gear is a generic gear, so use data type IAttack interface for attack's type.
        //if you had a Poison Bow, it might use a specific implementation of IAttack, like PoisonAttack.
        public abstract string GearName { get; }
		public abstract IAttack GearAttack { get; }

        //constructor (created by default by compiler)
		//methods
	}

	//DERIVED CLASS of Gear
	public class Sword : Gear
	{
        //fields
        //properties
		//what property definitions does the Sword class need to supply?
		public override string GearName
		{
			get
			{
				return "Sword";
			}
		}

		public override IAttack GearAttack
		{
			get
			{
				return new Slash();
			}
		}
		//constructor
		//methods
    }

    //DERIVED CLASS of Gear
	public class Dagger : Gear
	{
        //fields

        //properties
        public override string GearName
        {
            get
            {
                return "Dagger";
            }
        }

        public override IAttack GearAttack
		{
			get
			{
				return new Stab();
			}
		}
        //constructor
        //methods
    }
}

