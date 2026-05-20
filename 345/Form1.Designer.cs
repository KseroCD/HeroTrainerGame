namespace HeroTrainerGame
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblStrength = new System.Windows.Forms.Label();
            this.lblAgility = new System.Windows.Forms.Label();
            this.lblGold = new System.Windows.Forms.Label();
            this.lblEnergy = new System.Windows.Forms.Label();
            this.lblHealth = new System.Windows.Forms.Label();
            this.btnTrain = new System.Windows.Forms.Button();
            this.btnWork = new System.Windows.Forms.Button();
            this.btnBuy = new System.Windows.Forms.Button();
            this.btnFight = new System.Windows.Forms.Button();
            this.comboBoxShop = new System.Windows.Forms.ComboBox();
            this.lblPrice = new System.Windows.Forms.Label();
            this.gameTimer = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // lblStrength
            // 
            this.lblStrength.Location = new System.Drawing.Point(20, 20);
            this.lblStrength.Name = "lblStrength";
            this.lblStrength.Size = new System.Drawing.Size(100, 23);
            this.lblStrength.TabIndex = 0;
            this.lblStrength.Text = "Сила";
            // 
            // lblAgility
            // 
            this.lblAgility.Location = new System.Drawing.Point(20, 50);
            this.lblAgility.Name = "lblAgility";
            this.lblAgility.Size = new System.Drawing.Size(100, 23);
            this.lblAgility.TabIndex = 1;
            this.lblAgility.Text = "Ловкость";
            // 
            // lblGold
            // 
            this.lblGold.Location = new System.Drawing.Point(20, 80);
            this.lblGold.Name = "lblGold";
            this.lblGold.Size = new System.Drawing.Size(100, 23);
            this.lblGold.TabIndex = 2;
            this.lblGold.Text = "Золото";
            // 
            // lblEnergy
            // 
            this.lblEnergy.Location = new System.Drawing.Point(20, 110);
            this.lblEnergy.Name = "lblEnergy";
            this.lblEnergy.Size = new System.Drawing.Size(100, 23);
            this.lblEnergy.TabIndex = 3;
            this.lblEnergy.Text = "Энергия";
            // 
            // lblHealth
            // 
            this.lblHealth.Location = new System.Drawing.Point(20, 140);
            this.lblHealth.Name = "lblHealth";
            this.lblHealth.Size = new System.Drawing.Size(100, 23);
            this.lblHealth.TabIndex = 4;
            this.lblHealth.Text = "HP";
            // 
            // btnTrain
            // 
            this.btnTrain.Location = new System.Drawing.Point(23, 166);
            this.btnTrain.Name = "btnTrain";
            this.btnTrain.Size = new System.Drawing.Size(100, 37);
            this.btnTrain.TabIndex = 5;
            this.btnTrain.Text = "Тренироваться";
            this.btnTrain.Click += new System.EventHandler(this.btnTrain_Click);
            // 
            // btnWork
            // 
            this.btnWork.Location = new System.Drawing.Point(23, 209);
            this.btnWork.Name = "btnWork";
            this.btnWork.Size = new System.Drawing.Size(97, 36);
            this.btnWork.TabIndex = 6;
            this.btnWork.Text = "Работать";
            this.btnWork.Click += new System.EventHandler(this.btnWork_Click);
            // 
            // btnBuy
            // 
            this.btnBuy.Location = new System.Drawing.Point(219, 124);
            this.btnBuy.Name = "btnBuy";
            this.btnBuy.Size = new System.Drawing.Size(75, 23);
            this.btnBuy.TabIndex = 9;
            this.btnBuy.Text = "Купить";
            this.btnBuy.Click += new System.EventHandler(this.btnBuy_Click);
            // 
            // btnFight
            // 
            this.btnFight.Location = new System.Drawing.Point(217, 202);
            this.btnFight.Name = "btnFight";
            this.btnFight.Size = new System.Drawing.Size(99, 43);
            this.btnFight.TabIndex = 10;
            this.btnFight.Text = "В БОЙ!";
            this.btnFight.Click += new System.EventHandler(this.btnFight_Click);
            // 
            // comboBoxShop
            // 
            this.comboBoxShop.Location = new System.Drawing.Point(219, 47);
            this.comboBoxShop.Name = "comboBoxShop";
            this.comboBoxShop.Size = new System.Drawing.Size(121, 21);
            this.comboBoxShop.TabIndex = 7;
            this.comboBoxShop.SelectedIndexChanged += new System.EventHandler(this.comboBoxShop_SelectedIndexChanged);
            // 
            // lblPrice
            // 
            this.lblPrice.Location = new System.Drawing.Point(216, 89);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(100, 23);
            this.lblPrice.TabIndex = 8;
            this.lblPrice.Text = "Цена";
            // 
            // gameTimer
            // 
            this.gameTimer.Interval = 1000;
            this.gameTimer.Tick += new System.EventHandler(this.gameTimer_Tick);
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(450, 300);
            this.Controls.Add(this.lblStrength);
            this.Controls.Add(this.lblAgility);
            this.Controls.Add(this.lblGold);
            this.Controls.Add(this.lblEnergy);
            this.Controls.Add(this.lblHealth);
            this.Controls.Add(this.btnTrain);
            this.Controls.Add(this.btnWork);
            this.Controls.Add(this.comboBoxShop);
            this.Controls.Add(this.lblPrice);
            this.Controls.Add(this.btnBuy);
            this.Controls.Add(this.btnFight);
            this.Name = "Form1";
            this.Text = "Hero Trainer";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Label lblStrength;
        private System.Windows.Forms.Label lblAgility;
        private System.Windows.Forms.Label lblGold;
        private System.Windows.Forms.Label lblEnergy;
        private System.Windows.Forms.Label lblHealth;

        private System.Windows.Forms.Button btnTrain;
        private System.Windows.Forms.Button btnWork;
        private System.Windows.Forms.Button btnBuy;
        private System.Windows.Forms.Button btnFight;

        private System.Windows.Forms.ComboBox comboBoxShop;
        private System.Windows.Forms.Label lblPrice;

        private System.Windows.Forms.Timer gameTimer;
    }
}