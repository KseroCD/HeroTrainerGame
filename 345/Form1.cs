using System;
using System.Windows.Forms;

namespace HeroTrainerGame
{
    public partial class Form1 : Form
    {
        private int strength = 1;
        private int agility = 1;
        private int gold = 0;
        private int energy = 100;
        private int health = 100;

        private int workCooldown = 0;
        private int trainCooldown = 0;

        private bool inBattle = false;

        public Form1()
        {
            InitializeComponent();

            comboBoxShop.Items.Add("Витамин_X");
            comboBoxShop.Items.Add("Витамины");
            comboBoxShop.Items.Add("Энергетик");
            comboBoxShop.Items.Add("Аптечка");

            gameTimer.Start();
            UpdateStats();
        }

        private void UpdateStats()
        {
            lblStrength.Text = "Сила: " + strength;
            lblAgility.Text = "Ловкость: " + agility;
            lblGold.Text = "Золото: " + gold;
            lblEnergy.Text = "Энергия: " + energy;
            lblHealth.Text = "HP: " + health;
        }

        private void btnTrain_Click(object sender, EventArgs e)
        {
            if (trainCooldown > 0) return;
            if (energy <= 0) return;

            energy--;

            Random rnd = new Random();
            int roll = rnd.Next(1, 101);

            if (roll <= 33) strength++;
            else if (roll <= 66) agility++;
            else health++;

            trainCooldown = 5;
            UpdateStats();
        }

        private void btnWork_Click(object sender, EventArgs e)
        {
            if (workCooldown > 0) return;
            if (energy < 3) return;

            energy -= 3;
            gold += 10;

            Random rnd = new Random();
            if (rnd.Next(1, 101) <= agility)
                gold += 10;

            workCooldown = 5;
            UpdateStats();
        }

        private void comboBoxShop_SelectedIndexChanged(object sender, EventArgs e)
        {
            string item = comboBoxShop.SelectedItem.ToString();

            if (item == "Витамин_X") lblPrice.Text = "20";
            if (item == "Витамины") lblPrice.Text = "15";
            if (item == "Энергетик") lblPrice.Text = "30";
            if (item == "Аптечка") lblPrice.Text = "25";
        }

        private void btnBuy_Click(object sender, EventArgs e)
        {
            if (comboBoxShop.SelectedItem == null) return;

            string item = comboBoxShop.SelectedItem.ToString();

            if (item == "Витамин_X" && gold >= 20)
            {
                gold -= 20;
                strength += 5;
            }

            if (item == "Витамины" && gold >= 15)
            {
                gold -= 15;
                agility += 3;
            }

            if (item == "Энергетик" && gold >= 30)
            {
                gold -= 30;
                energy += 20;
            }

            if (item == "Аптечка" && gold >= 25)
            {
                gold -= 25;
                health += 25;
            }

            UpdateStats();
        }

        private void btnFight_Click(object sender, EventArgs e)
        {
            inBattle = true;

            BattleForm bf =
                new BattleForm(strength, agility, health);

            bf.ShowDialog();

            inBattle = false;

            gold += bf.RewardGold;
            UpdateStats();
        }

        private void gameTimer_Tick(object sender, EventArgs e)
        {
            if (!inBattle)
            {
                if (energy > 0) energy--;
            }

            if (workCooldown > 0)
            {
                workCooldown--;
                btnWork.Text = "Работа " + workCooldown;
            }
            else btnWork.Text = "Работать";

            if (trainCooldown > 0)
            {
                trainCooldown--;
                btnTrain.Text = "Тренировка " + trainCooldown;
            }
            else btnTrain.Text = "Тренироваться";

            if (energy <= 0 && !inBattle)
            {
                MessageBox.Show("Ты умер от усталости!");

                strength = 1;
                agility = 1;
                gold = 0;
                health = 100;
                energy = 100;

                Application.Exit();
            }

            UpdateStats();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}