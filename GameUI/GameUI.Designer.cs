namespace GameUI

{
    partial class GameUI
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblHeroPartyChar1 = new Label();
            lblHeroPartyChar2 = new Label();
            lblMonsterPartyChar1 = new Label();
            lblHero1CurrentHP = new Label();
            lblHero2CurrentHP = new Label();
            lblMonster1CurrentHP = new Label();
            lblHeroCharacter1MaxHP = new Label();
            lblHeroCharacter2MaxHP = new Label();
            lblHeroCharacter3MaxHP = new Label();
            btnStartGame = new Button();
            lblBattleHeader = new Label();
            lblVersusHeader = new Label();
            lblActionConfirmation = new Label();
            btnStandardAtk = new Button();
            btnDoNothing = new Button();
            btnEquipGear = new Button();
            lblCharacterDidNothing = new Label();
            btnGearBasedAttack = new Button();
            lblCharacterEquippedGear = new Label();
            lblGameOverAnnouncer = new Label();
            lblTargetCharacterDefeated = new Label();
            lblCharacterStdAtk = new Label();
            SuspendLayout();
            // 
            // lblHeroPartyChar1
            // 
            lblHeroPartyChar1.AutoSize = true;
            lblHeroPartyChar1.Location = new Point(20, 50);
            lblHeroPartyChar1.Name = "lblHeroPartyChar1";
            lblHeroPartyChar1.Size = new Size(76, 25);
            lblHeroPartyChar1.TabIndex = 0;
            lblHeroPartyChar1.Text = "[name1]";
            // 
            // lblHeroPartyChar2
            // 
            lblHeroPartyChar2.AutoSize = true;
            lblHeroPartyChar2.Location = new Point(20, 90);
            lblHeroPartyChar2.Name = "lblHeroPartyChar2";
            lblHeroPartyChar2.Size = new Size(76, 25);
            lblHeroPartyChar2.TabIndex = 1;
            lblHeroPartyChar2.Text = "[name2]";
            // 
            // lblMonsterPartyChar1
            // 
            lblMonsterPartyChar1.AutoSize = true;
            lblMonsterPartyChar1.Location = new Point(556, 200);
            lblMonsterPartyChar1.Name = "lblMonsterPartyChar1";
            lblMonsterPartyChar1.Size = new Size(76, 25);
            lblMonsterPartyChar1.TabIndex = 2;
            lblMonsterPartyChar1.Text = "[name3]";
            // 
            // lblHero1CurrentHP
            // 
            lblHero1CurrentHP.AutoSize = true;
            lblHero1CurrentHP.Location = new Point(294, 50);
            lblHero1CurrentHP.Name = "lblHero1CurrentHP";
            lblHero1CurrentHP.Size = new Size(110, 25);
            lblHero1CurrentHP.TabIndex = 3;
            lblHero1CurrentHP.Text = "[currentHP1]";
            // 
            // lblHero2CurrentHP
            // 
            lblHero2CurrentHP.AutoSize = true;
            lblHero2CurrentHP.Location = new Point(294, 90);
            lblHero2CurrentHP.Name = "lblHero2CurrentHP";
            lblHero2CurrentHP.Size = new Size(110, 25);
            lblHero2CurrentHP.TabIndex = 4;
            lblHero2CurrentHP.Text = "[currentHP2]";
            // 
            // lblMonster1CurrentHP
            // 
            lblMonster1CurrentHP.AutoSize = true;
            lblMonster1CurrentHP.Location = new Point(833, 200);
            lblMonster1CurrentHP.Name = "lblMonster1CurrentHP";
            lblMonster1CurrentHP.Size = new Size(110, 25);
            lblMonster1CurrentHP.TabIndex = 5;
            lblMonster1CurrentHP.Text = "[currentHP3]";
            // 
            // lblHeroCharacter1MaxHP
            // 
            lblHeroCharacter1MaxHP.AutoSize = true;
            lblHeroCharacter1MaxHP.Location = new Point(410, 50);
            lblHeroCharacter1MaxHP.Name = "lblHeroCharacter1MaxHP";
            lblHeroCharacter1MaxHP.Size = new Size(88, 25);
            lblHeroCharacter1MaxHP.TabIndex = 6;
            lblHeroCharacter1MaxHP.Text = "[maxHP1]";
            // 
            // lblHeroCharacter2MaxHP
            // 
            lblHeroCharacter2MaxHP.AutoSize = true;
            lblHeroCharacter2MaxHP.Location = new Point(410, 90);
            lblHeroCharacter2MaxHP.Name = "lblHeroCharacter2MaxHP";
            lblHeroCharacter2MaxHP.Size = new Size(88, 25);
            lblHeroCharacter2MaxHP.TabIndex = 7;
            lblHeroCharacter2MaxHP.Text = "[maxHP2]";
            // 
            // lblHeroCharacter3MaxHP
            // 
            lblHeroCharacter3MaxHP.AutoSize = true;
            lblHeroCharacter3MaxHP.Location = new Point(950, 200);
            lblHeroCharacter3MaxHP.Name = "lblHeroCharacter3MaxHP";
            lblHeroCharacter3MaxHP.Size = new Size(88, 25);
            lblHeroCharacter3MaxHP.TabIndex = 8;
            lblHeroCharacter3MaxHP.Text = "[maxHP3]";
            // 
            // btnStartGame
            // 
            btnStartGame.Location = new Point(652, 725);
            btnStartGame.Margin = new Padding(3, 4, 3, 4);
            btnStartGame.Name = "btnStartGame";
            btnStartGame.Size = new Size(166, 29);
            btnStartGame.TabIndex = 9;
            btnStartGame.Text = "START GAME";
            btnStartGame.UseVisualStyleBackColor = true;
            btnStartGame.Click += btnStartGame_Click;
            // 
            // lblBattleHeader
            // 
            lblBattleHeader.Location = new Point(75, 13);
            lblBattleHeader.Name = "lblBattleHeader";
            lblBattleHeader.Size = new Size(1000, 25);
            lblBattleHeader.TabIndex = 10;
            lblBattleHeader.Text = "====================   BATTLE   ====================";
            lblBattleHeader.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblVersusHeader
            // 
            lblVersusHeader.Location = new Point(75, 145);
            lblVersusHeader.Name = "lblVersusHeader";
            lblVersusHeader.Size = new Size(1000, 38);
            lblVersusHeader.TabIndex = 11;
            lblVersusHeader.Text = "--------------------------------------------------   [VS]   --------------------------------------------------";
            lblVersusHeader.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblActionConfirmation
            // 
            lblActionConfirmation.AutoSize = true;
            lblActionConfirmation.Location = new Point(52, 253);
            lblActionConfirmation.Name = "lblActionConfirmation";
            lblActionConfirmation.Size = new Size(152, 25);
            lblActionConfirmation.TabIndex = 12;
            lblActionConfirmation.Text = "It is [IsTurn] turn...";
            // 
            // btnStandardAtk
            // 
            btnStandardAtk.Location = new Point(52, 545);
            btnStandardAtk.Name = "btnStandardAtk";
            btnStandardAtk.Size = new Size(205, 34);
            btnStandardAtk.TabIndex = 13;
            btnStandardAtk.Text = "Attack";
            btnStandardAtk.UseVisualStyleBackColor = true;
            btnStandardAtk.Click += btnStandardAtk_Click;
            // 
            // btnDoNothing
            // 
            btnDoNothing.Location = new Point(52, 602);
            btnDoNothing.Name = "btnDoNothing";
            btnDoNothing.Size = new Size(205, 34);
            btnDoNothing.TabIndex = 14;
            btnDoNothing.Text = "Do Nothing";
            btnDoNothing.UseVisualStyleBackColor = true;
            btnDoNothing.Click += btnDoNothing_Click;
            // 
            // btnEquipGear
            // 
            btnEquipGear.Location = new Point(52, 660);
            btnEquipGear.Name = "btnEquipGear";
            btnEquipGear.Size = new Size(205, 34);
            btnEquipGear.TabIndex = 15;
            btnEquipGear.Text = "Equip Gear";
            btnEquipGear.UseVisualStyleBackColor = true;
            btnEquipGear.Click += btnEquipGear_Click;
            // 
            // lblCharacterDidNothing
            // 
            lblCharacterDidNothing.AutoSize = true;
            lblCharacterDidNothing.Location = new Point(52, 332);
            lblCharacterDidNothing.Name = "lblCharacterDidNothing";
            lblCharacterDidNothing.Size = new Size(393, 25);
            lblCharacterDidNothing.TabIndex = 16;
            lblCharacterDidNothing.Text = "[CurrentCharacter.CharacterName} did NOTHING";
            // 
            // btnGearBasedAttack
            // 
            btnGearBasedAttack.Location = new Point(52, 720);
            btnGearBasedAttack.Name = "btnGearBasedAttack";
            btnGearBasedAttack.Size = new Size(205, 34);
            btnGearBasedAttack.TabIndex = 17;
            btnGearBasedAttack.Text = "Gear Attack";
            btnGearBasedAttack.UseVisualStyleBackColor = true;
            btnGearBasedAttack.Click += btnGearBasedAttack_Click;
            // 
            // lblCharacterEquippedGear
            // 
            lblCharacterEquippedGear.AutoSize = true;
            lblCharacterEquippedGear.Location = new Point(52, 380);
            lblCharacterEquippedGear.Name = "lblCharacterEquippedGear";
            lblCharacterEquippedGear.Size = new Size(517, 25);
            lblCharacterEquippedGear.TabIndex = 18;
            lblCharacterEquippedGear.Text = "[CurrentCharacter.CharacterName] equipped a [Gear.GearName]!";
            // 
            // lblGameOverAnnouncer
            // 
            lblGameOverAnnouncer.AutoSize = true;
            lblGameOverAnnouncer.Location = new Point(52, 482);
            lblGameOverAnnouncer.Name = "lblGameOverAnnouncer";
            lblGameOverAnnouncer.Size = new Size(122, 25);
            lblGameOverAnnouncer.TabIndex = 19;
            lblGameOverAnnouncer.Text = "[battle.IsOver]";
            // 
            // lblTargetCharacterDefeated
            // 
            lblTargetCharacterDefeated.AutoSize = true;
            lblTargetCharacterDefeated.Location = new Point(52, 432);
            lblTargetCharacterDefeated.Name = "lblTargetCharacterDefeated";
            lblTargetCharacterDefeated.Size = new Size(425, 25);
            lblTargetCharacterDefeated.TabIndex = 20;
            lblTargetCharacterDefeated.Text = "[TargetCharacter.CharacterName] has been defeated!";
            // 
            // lblCharacterStdAtk
            // 
            lblCharacterStdAtk.AutoSize = true;
            lblCharacterStdAtk.Location = new Point(52, 292);
            lblCharacterStdAtk.Name = "lblCharacterStdAtk";
            lblCharacterStdAtk.Size = new Size(771, 25);
            lblCharacterStdAtk.TabIndex = 21;
            lblCharacterStdAtk.Text = "[CurrentCharacter.CharacterName] used [Character.StdAtk.AtkName] for [Atk.DmgDealt] damage";
            // 
            // GameUI
            // 
            AcceptButton = btnStartGame;
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1609, 792);
            Controls.Add(lblCharacterStdAtk);
            Controls.Add(lblTargetCharacterDefeated);
            Controls.Add(lblGameOverAnnouncer);
            Controls.Add(lblCharacterEquippedGear);
            Controls.Add(btnGearBasedAttack);
            Controls.Add(lblCharacterDidNothing);
            Controls.Add(btnEquipGear);
            Controls.Add(btnDoNothing);
            Controls.Add(btnStandardAtk);
            Controls.Add(lblActionConfirmation);
            Controls.Add(lblVersusHeader);
            Controls.Add(lblBattleHeader);
            Controls.Add(btnStartGame);
            Controls.Add(lblHeroCharacter3MaxHP);
            Controls.Add(lblHeroCharacter2MaxHP);
            Controls.Add(lblHeroCharacter1MaxHP);
            Controls.Add(lblMonster1CurrentHP);
            Controls.Add(lblHero2CurrentHP);
            Controls.Add(lblHero1CurrentHP);
            Controls.Add(lblMonsterPartyChar1);
            Controls.Add(lblHeroPartyChar2);
            Controls.Add(lblHeroPartyChar1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "GameUI";
            Text = "Battle";
            Load += UserInterface_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblHeroPartyChar1;
        private System.Windows.Forms.Label lblHeroPartyChar2;
        private System.Windows.Forms.Label lblMonsterPartyChar1;
        private System.Windows.Forms.Label lblHero1CurrentHP;
        private System.Windows.Forms.Label lblHero2CurrentHP;
        private System.Windows.Forms.Label lblMonster1CurrentHP;
        private System.Windows.Forms.Label lblHeroCharacter1MaxHP;
        private System.Windows.Forms.Label lblHeroCharacter2MaxHP;
        private System.Windows.Forms.Label lblHeroCharacter3MaxHP;
        private System.Windows.Forms.Button btnStartGame;
        private Label lblBattleHeader;
        public Label lblVersusHeader;
        private Label lblActionConfirmation;
        private Button btnStandardAtk;
        private Button btnDoNothing;
        private Button btnEquipGear;
        private Label lblCharacterDidNothing;
        private Button btnGearBasedAttack;
        private Label lblCharacterEquippedGear;
        private Label lblGameOverAnnouncer;
        private Label lblTargetCharacterDefeated;
        private Label lblCharacterStdAtk;
    }
}

