using System;
using System.IO;

namespace UncodedOne_Second_Try_With_Interfaces
{
    //NOTE: this class uses CSV files in TextEdit only! NOT Excel.
    //Excel CSV files introduced bugs by addding unwanted delimiters with forward slash /
    //By default, TextEdit uses rich text, which will not work for CSVs.
    //So when using TextEdit to manipulate files in this class, change the TextEdit file extension to .csv
    //Then load the .csv file saved in TextEdit.

	public class FileUtilities
	{
		//fields
		//properties
		//constructor (created by default by the compiler)

        //methods
        //Load method reads each line in the CSV exactly once and routes to the
        //correct party based on the PartyID in the first column.
        public List<Party> LoadMonsterBattle1File()
        {
            //read the CSV file, skipping the first row which is column headers.
            var lines = File.ReadAllLines("monsterBattles1-2TestTextEdit.csv").Skip(1);

            List<Party> parties = new List<Party>();

            Party monsterParty1 = new Party();
            Party monsterParty2 = new Party();
            Party monsterParty3 = new Party();
            parties.Add(monsterParty1);
            parties.Add(monsterParty2);
            parties.Add(monsterParty3);

            foreach (var line in lines)
            {
                //separate the string values by their commas.
                var columns = line.Split(',');

                //column 3 in CSV.
                Gear? gearCollectionItem = columns[2].Trim() switch
                {
                    "DaggerItem" => new Dagger(),
                    _ => null,
                };

                //column 4 in CSV.
                Gear ?equippedGear = columns[3].Trim() switch
                {
                    "nothingEquipped" => null,
                    "Dagger" => new Dagger(),
                    "Sword" => new Sword(),
                    _ => null, //default case is null
                };

                //column 2 in CSV. Skeleton characters get a Gear object at construction time.
                //UncodedOne characters don't.
                Character parsedCharacter = columns[1].Trim() switch
                {
                    "Skeleton" => new Skeleton(equippedGear),
                    "UncodedOne" => new UncodedOne(),
                    _ => new Skeleton(equippedGear),
                }; ;

                //column 1 in CSV that holds the PartyID.
                if (columns[0] == "1")
                {
                    monsterParty1.Characters.Add(parsedCharacter);
                    Console.WriteLine($"Added character to Party {columns[0]}");
                    monsterParty1.GearCollection.Add(gearCollectionItem);
                    
                }
                else if (columns[0] == "2")
                {
                    monsterParty2.Characters.Add(parsedCharacter);
                    Console.WriteLine($"Added character to Party {columns[0]}");
                    monsterParty2.GearCollection.Add(gearCollectionItem);
                }
                else if (columns[0] == "3")
                {
                    monsterParty3.Characters.Add(parsedCharacter);
                    Console.WriteLine($"Added character to Party {columns[0]}");
                    monsterParty3.GearCollection.Add(gearCollectionItem);
                }
            }
            return parties;
        }

        public void PrintMonsterBattle1(List<Party> parties)
        {
            foreach (Party party in parties)
            {
                foreach (Character parsedCharacter in party.Characters)
                {
                    if (parsedCharacter.EquippedGear != null)
                    {
                        Console.WriteLine($"{parsedCharacter.CharacterName} with a {parsedCharacter.EquippedGear.GearName} equipped.");
                    }
                    else
                        Console.WriteLine($"{parsedCharacter.CharacterName} with nothing equipped.");
                }
            }
            Console.WriteLine();
        }
    }
}

