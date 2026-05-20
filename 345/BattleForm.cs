using System;
using System.Drawing;
using System.Windows.Forms;

namespace HeroTrainerGame
{
    public partial class BattleForm : Form
    {
        int heroStr;
        int heroAgi;
        int heroHp;
        int bossHp;

        public int RewardGold = 0;

        Random rnd = new Random();

        // ВАЖНО: теперь создаём lblLog прямо здесь (чтобы не было ошибки)
        private Label lblLog;

        public BattleForm(int s, int a, int hp)
        {
            InitializeComponent();

            heroStr = s;
            heroAgi = a;
            heroHp = hp;

            bossHp = 100 + heroStr * 5;

            // создаём лог боя
            lblLog = new Label();
            lblLog.Location = new Point(30, 200);
            lblLog.Size = new Size(400, 40);
            lblLog.Text = "Бой начался";
            Controls.Add(lblLog);

            UpdateUI();
        }

        private void UpdateUI()
        {
            lblBoss.Text = "Boss HP: " + bossHp;
            lblHero.Text = "Hero HP: " + heroHp;
        }

        private void btnAttack_Click(object sender, EventArgs e)
        {
            int dmg = heroStr * 2;

            if (rnd.Next(1, 101) <= heroAgi)
                dmg *= 2;

            bossHp -= dmg;

            int bossDmg = rnd.Next(3, 8);
            heroHp -= bossDmg;

            if (bossHp < 0) bossHp = 0;
            if (heroHp < 0) heroHp = 0;

            lblLog.Text =
                "Ты: -" + dmg +
                " | Босс: -" + bossDmg;

            UpdateUI();

            if (bossHp <= 0)
            {
                RewardGold = rnd.Next(50, 151);
                MessageBox.Show("ПОБЕДА! +" + RewardGold + " золота");
                Close();
            }

            if (heroHp <= 0)
            {
                MessageBox.Show("ПОРАЖЕНИЕ!");
                Close();
            }
        }

        private void bossPic_Click(object sender, EventArgs e)
        {

        }

        private void heroPic_Click(object sender, EventArgs e)
        {

        }
    }
}