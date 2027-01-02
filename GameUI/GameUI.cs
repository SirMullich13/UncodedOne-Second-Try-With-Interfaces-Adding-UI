using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UncodedOne_Second_Try_With_Interfaces;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GameUI
{
    public partial class GameUI : Form
    {
        //fields
        private Battle _battle;

        //NEW CODE WRITTEN 12/27/2026
        //define a field that captures the last button clicked in the GameUI
        private ButtonActionType _lastButtonClicked;

        //properties
        public ButtonActionType LastButtonClicked { get; private set; }

        //constructor
        public GameUI(Battle battle)
        {
            InitializeComponent();
            //lblActionConfirmation.Text = "TEST";
            _battle = battle;

            //instantiate a new HumanPlayer object
            HumanPlayer player = new HumanPlayer();

            //NEW CODE WRITTEN 12/23/2026
            //SUBSCRIBES the HandleCharacterTurnChanged method to the event
            //+= here is not doing math. += is the event subscription operator
            _battle.CharacterTurnChanged += HandleCharacterTurnChanged;


            //NEW CODE WRITTEN 12/27/2026
            //QUESTION: do I need a SUBSCRIPTION to the event HandleButtonClicked; ?
            //technically I don't need GameUI to be a listener to HandleButtonClicked
            //for the Invoke method in SubmitPlayerAction to compile.

            //NEW CODE WRITTEN 12/26/2026
            //SUBSCRIBES the btnStandardAtk_Click to the button's Click event
            //_battle.AttackButtonClicked += btnStandardAtk_Click;

            //SUBSCRIBES the btnDoNothing_Click method to the button's Click event
            //do this by attaching the button's Click method to its Click event
            //_battle.DoNothingButtonClicked += btnDoNothing_Click;

            //SUBSCRIBES the btnEquipGear_Click method to the EquipGearButtonClicked event
            //_battle.EquipGearButtonClicked += btnEquipGear_Click;

            //SUBSCRIBES the btnGearBasedAttack_Click method to the GearBasedAttackButtonClicked event
            //_battle.GearBasedAttackButtonClicked += btnGearBasedAttack_Click;
        }

        //methods

        //NEW CODE WRITTEN 1/1/2027
        //this is the event handler method that listens to when a character uses his standard attack
        //and displays the attack name and damage to the UI control Label
        public void HandleCharacterUsedStandardAttack(Character targetCharacter, AttackData data)
        {
            //Console.WriteLine($"{character.StandardAttack.AttackName} dealt {data.DamageDealt} damage to {_target.CharacterName}");
            lblCharacterStdAtk.Text = $"{_battle.CurrentCharacter.CharacterName} used " +
                $"{_battle.CurrentCharacter.StandardAttack.AttackName} on " +
                $"{targetCharacter.CharacterName}. " +
                $"{_battle.CurrentCharacter.StandardAttack.AttackName} did {data.DamageDealt} damage to " +
                $"{targetCharacter.CharacterName}";
        }


        //NEW CODE WRITTEN 12/28/2026
        //this is the event handler method that listens to when a character attacks with gear
        //and displays the attack name to the UI control Label
        public void HandleCharacterUsedGearAttack()
        {
            lblCharacterEquippedGear.Text = $"{_battle.CurrentCharacter.CharacterName} used" +
                $" {_battle.CurrentCharacter.EquippedGear?.GearAttack.AttackName} on" +
                $" {_battle.GetEnemyPartyFor(_battle.CurrentCharacter).Characters[0].CharacterName}." +
                $" {_battle.CurrentCharacter.EquippedGear?.GearAttack.AttackName} dealt" +
                $" {_battle.CurrentCharacter.EquippedGear?.GearAttack.Create().DamageDealt} damage to" +
                $" {_battle.GetEnemyPartyFor(_battle.CurrentCharacter).Characters[0].CharacterName}." +
                $" {_battle.GetEnemyPartyFor(_battle.CurrentCharacter).Characters[0].CharacterName}" + " is now at" +
                $" {_battle.GetEnemyPartyFor(_battle.CurrentCharacter).Characters[0].CurrentHitPoints} /" +
                $" {_battle.GetEnemyPartyFor(_battle.CurrentCharacter).Characters[0].MaxHitPoints} HP";
        }

        //NEW CODE WRITTEN 12/30/2026
        public void CheckForWinner()
        {
            if (_battle.Monsters.Characters.Count == 0)
            {
                _battle.IsOver = true;
                lblGameOverAnnouncer.Text = "The heroes win. The Uncoded One was defeated!";
            }
            else if (_battle.Heroes.Characters.Count == 0)
            {
                _battle.IsOver = false;
                lblGameOverAnnouncer.Text = "The monsters win. The Uncoded One was defeated!";
            }
            else return;
        }

        //NEW CODE WRITTEN 1/1/2027
        //this is the event handler method that listens to when a character does nothing
        //and displays the corresponding message to the UI control Label
        public void HandleCharacterDidNothing()
        {
            lblCharacterDidNothing.Text = $"{_battle.CurrentCharacter.CharacterName} did NOTHING";
        }

        //this is the event handler method that listens to when a character is killed by a gear attack
        //i.e. reduced to 0 CurrentHP, and displays that message to the UI control Label
        public void HandleCharacterDefeated(Character targetCharacter)
        {
            if (!targetCharacter.IsAlive)
            {
                //Console.WriteLine($"{_target.CharacterName} has been defeated!");
                lblTargetCharacterDefeated.Text = $"{targetCharacter.CharacterName} has been defeated!";
            }
        }

        //NEW CODE WRITTEN 12/28/2026
        //this is the event handler method that listens to when a character successfully equips gear
        //and displays that message to the UI control Label
        public void HandleCharacterGearEquipped()
        {
            lblCharacterEquippedGear.Text = $"{_battle.CurrentCharacter.CharacterName.ToString()} equipped " +
                $"{_battle.CurrentCharacter.EquippedGear?.GearName.ToString()}.";
        }

        //this is the event handler method that listens to when a character moves their gear to inventory,
        //and displays that message to the UI control Label
        public void HandleCharacterGearMovedToInventory()
        {
            lblCharacterEquippedGear.Text = $"moved {_battle.GetPartyFor(_battle.CurrentCharacter).GearCollection[^1].GearName.ToString()} to inventory.";
        }

        //this is the event handler method that listens to when a character fails to equip gear,
        //and displays that message to the UI control Label
        public void HandleCharacterFailedGearEquip()
        {
            lblCharacterEquippedGear.Text = $"{_battle.CurrentCharacter.CharacterName.ToString()} tried to equip gear, but no gear is available.";
        }

        //NEW CODE WRITTEN 12/27/2026
        //this method that listens to and captures which button the human player clicked from the field.
        //it effectively captures/returns the action to supply to Battle later.
        public ButtonActionType HandleButtonClicked()
        {
            return _lastButtonClicked;
        }

        //NEW CODE WRITTEN 12/23/2026
        //attach the event CharacterTurnChanged to the method below.
        private void HandleCharacterTurnChanged()
        {
            //announce the character's turn
            lblActionConfirmation.Text = $"It is {_battle.CurrentCharacter?.CharacterName.ToString()}'s turn";
        }

        //UPDATE UI method
        public void UpdateUI()
        {
            if (_battle.IsOver)
            {
                lblMonster1CurrentHP.Text = _battle.DefeatedMonsters.Characters[0].CurrentHitPoints.ToString();

                //NEW CODE WRITTEN 1/1/2027
                //print debugging by temporarily suspending the program with a Message Box
                MessageBox.Show($"Enemy Skeleton CurrentHP: {lblMonster1CurrentHP.Text}");

                CheckForWinner();
            }
            else if (_battle.Heroes.Characters.Count == 1)
            {
                //NEW CODE WRITTEN 1/2/2027
                MessageBox.Show($"{_battle.DefeatedHeroes.Characters[0].CharacterName.ToString()} has been removed!");

                //this method should also update currentHP of ALL characters on the screen
                lblHero1CurrentHP.Text = _battle.DefeatedHeroes.Characters[0].CurrentHitPoints.ToString();

                //this is now the hero Skeleton's CurrentHP
                lblHero2CurrentHP.Text = _battle.Heroes.Characters[0].CurrentHitPoints.ToString();

                //NEW CODE WRITTEN 1/1/2027
                //print debugging by temporarily suspending the program with a Message Box
                MessageBox.Show($"Brian's CurrentHP: {lblHero1CurrentHP.Text}");
                MessageBox.Show($"Hero Skeleton CurrentHP: {lblHero2CurrentHP.Text}");

                //update the UI to show the results of the attackAction (i.e. HP decremented)
                lblMonster1CurrentHP.Text = _battle.Monsters.Characters[0].CurrentHitPoints.ToString();
            }
            else if (_battle.Heroes.Characters.Count == 2 && _battle.Monsters.Characters.Count > 0)
            {
                //this method should also update currentHP of ALL characters on the screen
                lblHero1CurrentHP.Text = _battle.Heroes.Characters[0].CurrentHitPoints.ToString();
                lblHero2CurrentHP.Text = _battle.Heroes.Characters[1].CurrentHitPoints.ToString();

                //update the UI to show the results of the attackAction (i.e. HP decremented)
                lblMonster1CurrentHP.Text = _battle.Monsters.Characters[0].CurrentHitPoints.ToString();
            }

        }

        private void btnStartGame_Click(object sender, EventArgs e)
        {
            //when the game starts, the current HP of all characters should be displayed. UpdateUI() does this.
            //calling UpdateUI() here removes duplicate code.
            UpdateUI();

            //remove text from the Label where the "Character.StandardAttack..." displays in UI
            lblCharacterStdAtk.Text = "";

            //remove text from the Label where "CharacterName has been defeated!" displays in UI
            lblTargetCharacterDefeated.Text = "";

            //remove text from the game over Label that displays in UI
            lblGameOverAnnouncer.Text = "";

            //remove text from the Label where "CharacterName did NOTHING" displays in UI
            lblCharacterDidNothing.Text = "";

            //remove text from the Label where gear based attack type, damage, and currentHP displays in UI
            lblCharacterEquippedGear.Text = "";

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

        //Attack button
        private void btnStandardAtk_Click(object? sender, EventArgs e)
        {
            //KEITH'S RECOMMENDED ATTACK BUTTON LOGIC (works)
            //use var for any atack
            //var's type is inferred by the compiler at compile time
            //compiler will infer attack variable as being of type IAction (since AttackAction is an implementation of IAction)
            //for now, only the TrueProgrammer attacks, since the concept of the character's current turn doesn't exist yet.

            //NEW CODE WRITTEN 12/30/2026
            if (_battle.IsOver == true)
            {
                return;
            }

            var attack = new AttackAction(_battle.CurrentCharacter.StandardAttack,
                    _battle.GetEnemyPartyFor(_battle.CurrentCharacter).Characters[0]);

            //NEW CODE WRITTEN 1/1/2027
            //SUBSCRIBE the HandleCharacterUsedStandardAttack method to the event
            attack.CharacterUsedStandardAttack += HandleCharacterUsedStandardAttack;



            attack.PerformAction(_battle, _battle.CurrentCharacter);

            CheckForWinner();

            UpdateUI();

            //NEW CODE WRITTEN 12/27/2026
            _battle.SubmitPlayerAction(ButtonActionType.AttackButton, _battle);
        }

        //this button performs a do nothing action by calling PerformAction
        private void btnDoNothing_Click(object? sender, EventArgs e)
        {
            //first, need to declare a variable and instantiate a new DoNothing action
            //now the DoNothing object needs to perform the action
            var doNothing = new DoNothingAction();

            //NEW CODE WRITTEN 1/1/2027
            //SUBSCRIBE the HandleCharacterDidNothing method to the event.
            //you can subscribe inside a method, not just inside a constructor
            doNothing.CharacterDidNothing += HandleCharacterDidNothing;


            //this method doesn't know about TrueProgrammer
            doNothing.PerformAction(_battle, _battle.CurrentCharacter);

            //reflect the text "{character.CharacterName} did NOTHING" in the UI
            lblCharacterDidNothing.Text = _battle.CurrentCharacter.CharacterName.ToString() + " did NOTHING";

            //NEW CODE WRITTEN 12/27/2026
            _battle.SubmitPlayerAction(ButtonActionType.DoNothingButton, _battle);
        }

        //this button performs an Equip action
        //Note: the gameUI object does NOT need to be unsubscribed from the equipGear object
        //handler methods in the body of this method b/e when this btnEquipGear_Click() method returns,
        //it drops the last reference to that equipGear object, so the object no longer exists in memory
        private void btnEquipGear_Click(object? sender, EventArgs e)
        {
            //first, we need to declare a variable and instantiate a new EquipAction object
            var equipGear = new EquipGearAction();

            //NEW CODE WRITTEN 12/28/2026
            //SUBSCRIBE the HandleCharacterFailedGearEquip method to the event.
            //you can subscribe inside a method, not just inside a constructor.
            equipGear.CharacterFailedGearEquip += HandleCharacterFailedGearEquip;

            //SUBSCRIBE the HandleCharacterGearMovedToInventory method to the event.
            equipGear.CharacterGearMovedToInventory += HandleCharacterGearMovedToInventory;

            //SUBSCRIBE the HandleCharacterGearEquipped method to the event.
            equipGear.CharacterGearEquipped += HandleCharacterGearEquipped;

            //have the equip action object call perform action to perform it
            //this action moves the gear FROM the Party's inventory (GearCollection) TO the Character (EquippedGear).
            //assign this character's EquippedGear to the first item in the current Party's GearCollection.
            equipGear.PerformAction(_battle, _battle.CurrentCharacter);

            UpdateUI();

            //NEW CODE WRITTEN 12/27/2026
            _battle.SubmitPlayerAction(ButtonActionType.EquipGearButton, _battle);
        }
        private void btnGearBasedAttack_Click(object? sender, EventArgs e)
        {
            //NEW CODE WRITTEN 12/29/2026
            //added this null guard on EquippedGear so the compiler does not think EquippedGear
            //can be null here, which would throw a NullReferenceException when .GearAttack is read.
            if (_battle.CurrentCharacter.EquippedGear == null)
            {
                return;
            }
            var gearBasedAttack = new GearBasedAttackAction(_battle.CurrentCharacter.EquippedGear.GearAttack,
                _battle.GetEnemyPartyFor(_battle.CurrentCharacter).Characters[0]);

            //SUBSCRIBE the HandleCharacterUsedGearAttack event handler method to the event
            gearBasedAttack.CharacterUsedGearAttack += HandleCharacterUsedGearAttack;

            //NEW CODE WRITTEN 1/2/2027
            //SUBSCRIBES the HandleCharacterDefeated event handler method to the event
            gearBasedAttack.CharacterDefeated += HandleCharacterDefeated;


            gearBasedAttack.PerformAction(_battle, _battle.CurrentCharacter);

            CheckForWinner();

            UpdateUI();

            //NEW CODE WRITTEN 12/27/2026
            _battle.SubmitPlayerAction(ButtonActionType.GearBasedAttackButton, _battle);
        }

        //this method runs when the battle is over.
        //the purpose of UnsubscribeBattle() is to unsubscribe gameUI object from battle object b/c
        //objects that stay subscribed will NOT get garbage collected.
        //the event CharacterTurnChanged is an Action, which is a pre-defined delegate type.
        //a delegate is a reference type. this means the Action delegate backing CharacterTurnChanged
        //will hold a reference to any object subscribed to it.
        //that means a gameUI game object can survive in memory by being subscribed to an event and
        //nothing else. if an object is accidentally surviving because of an event subscription alone,
        //it is called an EVENT LEAK, which can cause a nasty bug.
        public void UnsubscribeBattle()
        {
            //check for battle object being null. You can't unsubscribe from a null object
            if (_battle != null)
            {
                //unsubscribe GameUI's event handler HandleCharacterTurnChanged() from the
                //old battle object's CharacterTurnChanged event.
                _battle.CharacterTurnChanged -= HandleCharacterTurnChanged;
            }
        }

        //keeping this WinForms method for reference or later use only...
        private void UserInterface_Load(object sender, EventArgs e)
        {
            //UserInterface_Load runs once right before the control is first displayed — typically
            //used for initial data binding, layout tweaks, or starting state.
            //it is a method that's subscribed to the Load event (shown in GameUI.Designer.cs).
            //so when Load event FIRES, the UserInterface_Load method is called,
            //and the code in the method below is executed.

            //what is the UI's starting state?
            //showing the values of the UI control's Text properties. This helps me stay oriented in UI layout.
            //note, I wrote these Text properties are in GameUI.cs [Design], not in code in this class.
            //HandleCharacterTurnChanged() handles and updates UI to display which character's turn it is.
        }

    }
}
