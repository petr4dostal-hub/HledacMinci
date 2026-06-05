//Petr
//Dostál
//3C.1
//PVA 
//CoinHunter
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StartMenu
{
    public partial class KonecMenu : Form
    {
        public Form1 HlavniFormular { get; set; }

        public KonecMenu()
        {
            InitializeComponent();
        }

        public KonecMenu(string vysledek, Color barva) : this()
        {
            VysledeVysledek.Text = vysledek;
            VysledeVysledek.ForeColor = barva;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (HlavniFormular != null)
                HlavniFormular.RestartujHru();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (HlavniFormular != null)
                HlavniFormular.VratZpatkyMenu();
        }

    }
}
