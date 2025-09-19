using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Channels;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HeroApp
{
    public partial class Form1 : Form
    {
        List<Hero> heroList = Hero.GetHeros();
        public Form1()
        {
            InitializeComponent();
            InitGui();
        }
        
        void InitGui()
        {
            txtName.Text = "Iceman";
            updownAge.Value = 30;
            chkIsGood.Checked = true;
            cboPower.DataSource = Enum.GetNames(typeof(PowerEnum));
            cboPower.Text = PowerEnum.Elemental_Control.ToString();

            dgvHeros.DataSource = heroList;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            Hero hero = Find();
            if (hero != null)
            {
                heroList.Remove(hero);
                showHero(heroList[0]);
            }
            else
            {
                MessageBox.Show($"could npt find hero with name {txtName.Text}");
            }
        }
        private Hero Find()
        {
            foreach (Hero hero in heroList)
            {
                if (hero.Name == txtName.Text)
                {
                    return hero;
                }
            }
            return null;
        }

    void showHero(Hero hero)
        {
            txtName.Text = hero.Name;
            updownAge.Value = hero.Age;
            chkIsGood.Checked = hero.IsGood;
            cboPower.Text= hero.Power.ToString();

            dgvHeros.DataSource = null;
            dgvHeros.DataSource = heroList;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            Hero hero = Find();
            if (hero != null)
            {
                heroList.Remove(hero);
                showHero(heroList[0]);
            }
            else
            {
                MessageBox.Show($"could not find Hero with name {txtName.Text}");
            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            txtName.Text = "";
            updownAge.Value = 0;
            chkIsGood.Checked = false;
            cboPower.Text = "";
        }
    }
}
