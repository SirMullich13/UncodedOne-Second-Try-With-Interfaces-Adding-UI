using System;
namespace UncodedOne_Second_Try_With_Interfaces
{
    //create a Record that represents and produces attack data for a specific use of an attack.
    //Records are just classes with a compact syntax.
    //Why a Record? When you want to represent objects that are data-centric, immutable, and w/value semantics.

    //using this Record enables you to extend it in the future to e.g. different damage types, damage over time.
    //E.g. when adding damageType, just add a property on AttackData:
    //In Attack (interface) sets the damageType, attack command will apply those damages.
    public record AttackData(int DamageDealt); //Records use UpperCamelCase for their parameter names.

    //AttackData constructor
    //behind the scenes, the compiler takes the Record declaration line and manufactures a new AttackData class
    //that has a constructor defined like so:
    //public class AttackData
    //{
    //public int damageDealt {get; init;} --> this is a field
    //public AttackData(int DamageDealt) {DamageDealt = damageDealt;} --> this is a constructor
    //}

}

