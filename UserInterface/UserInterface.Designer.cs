namespace UserInterface
{
    partial class UserInterface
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
            this.lblHeroPartyChar1 = new System.Windows.Forms.Label();
            this.lblHeroPartyChar2 = new System.Windows.Forms.Label();
            this.lblMonsterPartyChar1 = new System.Windows.Forms.Label();
            this.lblHero1CurrentHP = new System.Windows.Forms.Label();
            this.lblHero2CurrentHP = new System.Windows.Forms.Label();
            this.lblMonster1CurrentHP = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnTest = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblHeroPartyChar1
            // 
            this.lblHeroPartyChar1.AutoSize = true;
            this.lblHeroPartyChar1.Location = new System.Drawing.Point(18, 20);
            this.lblHeroPartyChar1.Name = "lblHeroPartyChar1";
            this.lblHeroPartyChar1.Size = new System.Drawing.Size(66, 20);
            this.lblHeroPartyChar1.TabIndex = 0;
            this.lblHeroPartyChar1.Text = "[name1]";
            this.lblHeroPartyChar1.Click += new System.EventHandler(this.label1_Click);
            // 
            // lblHeroPartyChar2
            // 
            this.lblHeroPartyChar2.AutoSize = true;
            this.lblHeroPartyChar2.Location = new System.Drawing.Point(18, 47);
            this.lblHeroPartyChar2.Name = "lblHeroPartyChar2";
            this.lblHeroPartyChar2.Size = new System.Drawing.Size(66, 20);
            this.lblHeroPartyChar2.TabIndex = 1;
            this.lblHeroPartyChar2.Text = "[name2]";
            // 
            // lblMonsterPartyChar1
            // 
            this.lblMonsterPartyChar1.AutoSize = true;
            this.lblMonsterPartyChar1.Location = new System.Drawing.Point(500, 179);
            this.lblMonsterPartyChar1.Name = "lblMonsterPartyChar1";
            this.lblMonsterPartyChar1.Size = new System.Drawing.Size(66, 20);
            this.lblMonsterPartyChar1.TabIndex = 2;
            this.lblMonsterPartyChar1.Text = "[name3]";
            // 
            // lblHero1CurrentHP
            // 
            this.lblHero1CurrentHP.AutoSize = true;
            this.lblHero1CurrentHP.Location = new System.Drawing.Point(265, 20);
            this.lblHero1CurrentHP.Name = "lblHero1CurrentHP";
            this.lblHero1CurrentHP.Size = new System.Drawing.Size(98, 20);
            this.lblHero1CurrentHP.TabIndex = 3;
            this.lblHero1CurrentHP.Text = "[currentHP1]";
            // 
            // lblHero2CurrentHP
            // 
            this.lblHero2CurrentHP.AutoSize = true;
            this.lblHero2CurrentHP.Location = new System.Drawing.Point(265, 46);
            this.lblHero2CurrentHP.Name = "lblHero2CurrentHP";
            this.lblHero2CurrentHP.Size = new System.Drawing.Size(98, 20);
            this.lblHero2CurrentHP.TabIndex = 4;
            this.lblHero2CurrentHP.Text = "[currentHP2]";
            this.lblHero2CurrentHP.Click += new System.EventHandler(this.label5_Click);
            // 
            // lblMonster1CurrentHP
            // 
            this.lblMonster1CurrentHP.AutoSize = true;
            this.lblMonster1CurrentHP.Location = new System.Drawing.Point(750, 179);
            this.lblMonster1CurrentHP.Name = "lblMonster1CurrentHP";
            this.lblMonster1CurrentHP.Size = new System.Drawing.Size(98, 20);
            this.lblMonster1CurrentHP.TabIndex = 5;
            this.lblMonster1CurrentHP.Text = "[currentHP3]";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(369, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 20);
            this.label1.TabIndex = 6;
            this.label1.Text = "/ 25";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(369, 47);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(26, 20);
            this.label2.TabIndex = 7;
            this.label2.Text = "/ 5";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(855, 179);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(26, 20);
            this.label3.TabIndex = 8;
            this.label3.Text = "/ 5";
            // 
            // btnTest
            // 
            this.btnTest.Location = new System.Drawing.Point(227, 264);
            this.btnTest.Name = "btnTest";
            this.btnTest.Size = new System.Drawing.Size(75, 23);
            this.btnTest.TabIndex = 9;
            this.btnTest.Text = "Test";
            this.btnTest.UseVisualStyleBackColor = true;
            this.btnTest.Click += new System.EventHandler(this.btnTest_Click);
            // 
            // UserInterface
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1448, 634);
            this.Controls.Add(this.btnTest);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblMonster1CurrentHP);
            this.Controls.Add(this.lblHero2CurrentHP);
            this.Controls.Add(this.lblHero1CurrentHP);
            this.Controls.Add(this.lblMonsterPartyChar1);
            this.Controls.Add(this.lblHeroPartyChar2);
            this.Controls.Add(this.lblHeroPartyChar1);
            this.Name = "UserInterface";
            this.Text = "Battle";
            this.Load += new System.EventHandler(this.UserInterface_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblHeroPartyChar1;
        private System.Windows.Forms.Label lblHeroPartyChar2;
        private System.Windows.Forms.Label lblMonsterPartyChar1;
        private System.Windows.Forms.Label lblHero1CurrentHP;
        private System.Windows.Forms.Label lblHero2CurrentHP;
        private System.Windows.Forms.Label lblMonster1CurrentHP;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnTest;
    }
}

