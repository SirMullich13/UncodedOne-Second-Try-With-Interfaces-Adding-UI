using System;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace UncodedOne_Second_Try_With_Interfaces
{
	//create a Record that represents a list of menu options that produces data for the menu options.
	//Records are just classes with a compact syntax.
	//Records use UpperCamelCase for their parameter names.
	public record MenuItem(string Description, bool IsEnabled, IAction ActionToPerform)
	{
        //fields
        //properties

        //constructor
        //behind the scenes, the compiler takes the Record declaration line and manufactures a new MenuItem
        //class with a constructor like so:
        //
        //public class MenuItem
        //{
        //      public string description       { get; init; } --> this is a field
        //      public string isEnabled         { get; init; } --> this is a field
        //      public IAction actionToPerform  { get; init; } --> this is a field
        //
        //  public MenuItem(string Description, bool IsEnabled, IAction ActionToPerform)
        //{
        //      Description     = description;
        //      IsEnabled       = isEnabled;
        //      ActionToPerform = actionToPerform;
        //}
        //}

        //methods
    }

}

