namespace HeroTrainerGame
{
    partial class BattleForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblBoss;
        private System.Windows.Forms.Label lblHero;
        private System.Windows.Forms.Button btnAttack;

        private System.Windows.Forms.PictureBox heroPic;
        private System.Windows.Forms.PictureBox bossPic;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BattleForm));
            this.lblBoss = new System.Windows.Forms.Label();
            this.lblHero = new System.Windows.Forms.Label();
            this.btnAttack = new System.Windows.Forms.Button();
            this.heroPic = new System.Windows.Forms.PictureBox();
            this.bossPic = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.heroPic)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bossPic)).BeginInit();
            this.SuspendLayout();
            // 
            // lblBoss
            // 
            this.lblBoss.Location = new System.Drawing.Point(300, 20);
            this.lblBoss.Name = "lblBoss";
            this.lblBoss.Size = new System.Drawing.Size(100, 23);
            this.lblBoss.TabIndex = 0;
            // 
            // lblHero
            // 
            this.lblHero.Location = new System.Drawing.Point(30, 20);
            this.lblHero.Name = "lblHero";
            this.lblHero.Size = new System.Drawing.Size(100, 23);
            this.lblHero.TabIndex = 1;
            // 
            // btnAttack
            // 
            this.btnAttack.Location = new System.Drawing.Point(163, 221);
            this.btnAttack.Name = "btnAttack";
            this.btnAttack.Size = new System.Drawing.Size(119, 38);
            this.btnAttack.TabIndex = 2;
            this.btnAttack.Text = "УДАРИТЬ";
            this.btnAttack.Click += new System.EventHandler(this.btnAttack_Click);
            // 
            // heroPic
            // 
            this.heroPic.BackColor = System.Drawing.Color.Transparent;
            this.heroPic.Image = global::_345.Properties.Resources.Hero1;
            this.heroPic.Location = new System.Drawing.Point(50, 80);
            this.heroPic.Name = "heroPic";
            this.heroPic.Size = new System.Drawing.Size(100, 100);
            this.heroPic.TabIndex = 3;
            this.heroPic.TabStop = false;
            this.heroPic.Click += new System.EventHandler(this.heroPic_Click);
            // 
            // bossPic
            // 
            this.bossPic.BackColor = System.Drawing.Color.Transparent;
            this.bossPic.Image = global::_345.Properties.Resources.boss;
            this.bossPic.Location = new System.Drawing.Point(300, 80);
            this.bossPic.Name = "bossPic";
            this.bossPic.Size = new System.Drawing.Size(100, 100);
            this.bossPic.TabIndex = 4;
            this.bossPic.TabStop = false;
            this.bossPic.Click += new System.EventHandler(this.bossPic_Click);
            // 
            // BattleForm
            // 
            this.ClientSize = new System.Drawing.Size(450, 300);
            this.Controls.Add(this.lblBoss);
            this.Controls.Add(this.lblHero);
            this.Controls.Add(this.btnAttack);
            this.Controls.Add(this.heroPic);
            this.Controls.Add(this.bossPic);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "BattleForm";
            this.Text = "Battle";
            ((System.ComponentModel.ISupportInitialize)(this.heroPic)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bossPic)).EndInit();
            this.ResumeLayout(false);

        }
        
    }
}