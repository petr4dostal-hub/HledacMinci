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
    public partial class Napoveda : Form
    {
        public Napoveda()
        {
            InitializeComponent();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            if (this.Parent is Form1 hlavniOkno)
            {
                hlavniOkno.VratZpatkyMenu();
            }
        }
    }
}