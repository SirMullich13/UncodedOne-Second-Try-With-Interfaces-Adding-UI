using System;
namespace UncodedOne_Second_Try_With_Interfaces
{
	public class UberConsole
	{
		//fields
		//properties
		//constructor (created by default by compiler)
        //methods


		//refactor PrintBattleStatus method into two methods, one for printing heroes party status,
		//the other for printing monsters party status
		public void PrintHeroesBattleStatus(Battle battle)
		{
            Console.WriteLine();
            Console.WriteLine("============================  BATTLE  =================================");

            foreach (Character hero in battle.Heroes.Characters)
			{
                HighlightHeroesTurn(hero, battle);
                if (hero.IsAlive)
                {
                    Console.WriteLine($"{hero.CharacterName,-10} [{hero.EquippedGear?.GearName,-6}]          ( {hero.CurrentHitPoints}/{hero.MaxHitPoints} )");
                    Console.ForegroundColor = ConsoleColor.White;
                }
            }   
            Console.WriteLine("------------------------------  VS  -----------------------------------");
        }

		public void PrintMonstersBattleStatus(Battle battle)
		{
            foreach (Character monster in battle.Monsters.Characters)
            {
                if (monster.IsAlive)
                {
                    HighlightMonstersTurn(monster, battle);
                    Console.WriteLine($"{monster.CharacterName,50} [{monster.EquippedGear?.GearName,-6}]     ( {monster.CurrentHitPoints}/{monster.MaxHitPoints} )");
                    Console.ForegroundColor = ConsoleColor.White;
                }
            }
            Console.WriteLine("=======================================================================");
        }

		public void HighlightHeroesTurn(Character character, Battle battle)
		{
			if (character.IsTurn && battle.GetPartyFor(character) == battle.Heroes)
				Console.ForegroundColor = ConsoleColor.Yellow;
        }

		public void HighlightMonstersTurn(Character character, Battle battle)
		{
			if (character.IsTurn && battle.GetPartyFor(character) == battle.Monsters)
                Console.ForegroundColor = ConsoleColor.Yellow;
		}

        public void HighlightNewMonsterWave()
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("A new wave of monsters has appeared!");
            Console.ForegroundColor = ConsoleColor.White;
        }

    }
}

