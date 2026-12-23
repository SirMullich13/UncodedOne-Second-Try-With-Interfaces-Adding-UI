using System;
using System.Collections.Generic;
using System.Linq;
namespace UncodedOne_Second_Try_With_Interfaces
{
    public class Party
    {
        //fields
        //properties
        //each Party is controlled by a computerPlayer that is accessible (read/write)
        //to other classes and their method. Player property is used in core game loop RunBattle()
        public IPlayer Player { get; set; }

        //ORIGINAL WORKING CODE BELOW THIS LINE
        public List<Character> Characters { get; } = new List<Character>();

        //testing parsing code below
        //public List<Character> Characters { get; set; } = new List<Character>();

        //a Party can hold a collection of gear. Gear is shared among Party members.
        public List<Gear> GearCollection { get; set; } = new List<Gear>();

        //constructor (created by default by compiler)
        //methods
        

    }
}

