//Petr
//Dostál
//3C.1
//PVA 
//CoinHunter
using System;
using System.Drawing;
using System.Windows.Forms;

namespace StartMenu
{
    public partial class Form1 : Form
    {
        GameScreen gameWindow;

        public Form1()
        {
            InitializeComponent();
            this.KeyPreview = true;
        }
        
        private void LoadGame(object sender, EventArgs e)
        {
            this.Controls.Clear();
            gameWindow = new GameScreen();

            gameWindow.OnKonecHry += UkonciHruAOtevriMenu;
            gameWindow.TopLevel = false;
            gameWindow.FormBorderStyle = FormBorderStyle.None;
            gameWindow.Dock = DockStyle.Fill;

            this.Controls.Add(gameWindow);
            gameWindow.Show();
        }

        //načtení basic infa
        private void LoadBasicInfo(object sender, EventArgs e)
        {
            this.Controls.Clear();
            Napoveda basicInfoWindow = new Napoveda();
            basicInfoWindow.TopLevel = false;
            basicInfoWindow.FormBorderStyle = FormBorderStyle.None;
            basicInfoWindow.Dock = DockStyle.Fill;
            this.Controls.Add(basicInfoWindow);
            basicInfoWindow.Show();
        }

        public void VratZpatkyMenu()
        {
            this.Controls.Clear();
            this.InitializeComponent();
        }

        //otevře konečící obrazovjku 
        public void UkonciHruAOtevriMenu(string zprava, Color barva)
        {
            this.Controls.Clear();
            KonecMenu menu = new KonecMenu(zprava, barva);

            menu.HlavniFormular = this;
            menu.TopLevel = false;
            menu.FormBorderStyle = FormBorderStyle.None;
            menu.Dock = DockStyle.Fill;

            this.Controls.Add(menu);
            menu.Show();
        }

        public void RestartujHru()
        {
            this.Controls.Clear();
            LoadGame(null, null);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (gameWindow != null)
            {
                if (msg.Msg == 0x100 || msg.Msg == 0x104)
                {
                    gameWindow.KeyJeDole(this, new KeyEventArgs(keyData));
                    if (keyData == Keys.Left || keyData == Keys.Right ||
                        keyData == Keys.Up || keyData == Keys.Down)
                    {
                        return true;
                    }
                }
                else if (msg.Msg == 0x101 || msg.Msg == 0x105)
                {
                    gameWindow.KeyJeNahore(this, new KeyEventArgs(keyData));
                    if (keyData == Keys.Left || keyData == Keys.Right ||
                        keyData == Keys.Up || keyData == Keys.Down)
                    {
                        return true;
                    }
                }
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void Konec(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}