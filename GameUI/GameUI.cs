using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UncodedOne_Second_Try_With_Interfaces;

namespace GameUI
{
    public partial class GameUI : Form
    {
        //fields
        //Store the Player (or IPlayer), as a private field on GameUI, initialize it when the form/battle starts,
        //and read/update it inside event handlers.
        //private readonly IPlayer _player; //make it read only since it's a field we don't want to change after construction.

        private Battle _battle;


        //properties

        //constructor
        public GameUI(Battle battle)
        {
            InitializeComponent();

            _battle = battle;

    
            //instantiate a new HumanPlayer object
            HumanPlayer player = new HumanPlayer();

            //initialize the value for the _currentCharacter field.
            //the _currentCharacter should be whose IsTurn property is true.
            //_currentCharacter = _battle.Heroes.Characters[0];

            
        }

        //UPDATE TURN method

        private void UpdateTurn()
        {
            if (_battle.CurrentCharacter.IsTurn)
            {
                lblActionConfirmation.Text = "It is" + _battle.CurrentCharacter.CharacterName.ToString() + "turn";
            }
        }

        //UPDATE UI method
        private void UpdateUI()
        {
            //this method should also update currentHP of ALL characters on the screen
            lblHero1CurrentHP.Text = _battle.Heroes.Characters[0].CurrentHitPoints.ToString();
            lblHero2CurrentHP.Text = _battle.Heroes.Characters[1].CurrentHitPoints.ToString();

            //update the UI to show the results of the attackAction (i.e. HP decremented)
            lblMonster1CurrentHP.Text = _battle.Monsters.Characters[0].CurrentHitPoints.ToString();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void UserInterface_Load(object sender, EventArgs e)
        {

        }

        private void btnStartGame_Click(object sender, EventArgs e)
        {
            //when the game starts, the current HP of all characters should be displayed. UpdateUI() does this.
            //calling UpdateUI() here removes duplicate code.
            UpdateUI();

            //assign the TrueProgrammer's properties to the UI, left to right in UI
            lblHeroPartyChar1.Text = _battle.Heroes.Characters[0].CharacterName.ToString();
            lblHeroCharacter1MaxHP.Text = $"/ {_battle.Heroes.Characters[0].MaxHitPoints}";

            //assign the heroes Skeleton's properties to the UI
            lblHeroPartyChar2.Text = _battle.Heroes.Characters[1].CharacterName.ToString();
            lblHeroCharacter2MaxHP.Text = $"/ {_battle.Heroes.Characters[1].MaxHitPoints}";

            //assign the monsters Skeleton's properties to the UI
            lblMonsterPartyChar1.Text = _battle.Monsters.Characters[0].CharacterName.ToString();
            lblHeroCharacter3MaxHP.Text = $"/ {_battle.Monsters.Characters[0].MaxHitPoints}";
        }

        private void lblHeroPartyChar2_Click(object sender, EventArgs e)
        {

        }

        //Attack button
        private void btnStandardAtk_Click(object sender, EventArgs e)
        {
            //KEITH'S RECOMMENDED ATTACK BUTTON LOGIC (works)
            //use var for any atack
            //var's type is inferred by the compiler at compile time
            //compiler will infer attack variable as being of type IAction (since AttackAction is an implementation of IAction)
            //for now, only the TrueProgrammer attacks, since the concept of the character's current turn doesn't exist yet.
            /*
            var attack = new AttackAction(_trueProgrammer.StandardAttack, _enemySkeleton);
            attack.PerformAction(_battle, _trueProgrammer);
            UpdateUI(_battle);
            */

            
            var attack = new AttackAction(_battle.CurrentCharacter.StandardAttack,
                    _battle.GetEnemyPartyFor(_battle.CurrentCharacter).Characters[0]);
            attack.PerformAction(_battle, _battle.CurrentCharacter);
            UpdateUI();
            UpdateTurn();


        }

        private void lblCharacterIsTurn_Click(object sender, EventArgs e)
        {

        }

        //this button performs a do nothing action by calling PerformAction
        private void btnDoNothing_Click(object sender, EventArgs e)
        {
            //first, need to declare a variable and instantiate a new DoNothing action
            //now the DoNothing object needs to perform the action
            var doNothing = new DoNothingAction();
            //this method doesn't know about TrueProgrammer
            doNothing.PerformAction(_battle, _battle.CurrentCharacter);

            //how do we reflect the text "{character.CharacterName} did NOTHING" in the UI?
            lblCurrentCharacter.Text = _battle.CurrentCharacter.CharacterName.ToString() + " did NOTHING";
        }

        //this button performs an Equip action
        private void btnEquip_Click(object sender, EventArgs e)
        {
            //first, we need to declare a variable and instantiate a new EquipAction object
            var equip = new EquipGearAction();

            //have the equip action call perform action to perform it
            equip.PerformAction(_battle, _battle.CurrentCharacter);

            //to reflect the character equipping gear, the equipped item's name goes in brackets
            //next to the character's name. leave this for later...
        }
    }
}
