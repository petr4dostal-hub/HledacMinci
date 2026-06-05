//Petr
//Dostál
//3C.1
//PVA 
//CoinHunter
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace StartMenu
{
    public partial class GameScreen : Form
    {
        Image Hrac;
        Random coinSpawn = new Random();
        public event Action<string, Color> OnKonecHry;
        System.Media.SoundPlayer zvukMince = new System.Media.SoundPlayer("money.wav");

        bool jdidoleva, jdipravo, jdihore, jdidolu;
        int speed = 50;
        int okraj = 70;

        int skoreHrac = 0;
        int poziceX = 50;
        int poziceY = 100;
        int vyska = 50;
        int sirka = 50;

        Image coin;
        List<Rectangle> seznamMinci = new List<Rectangle>();
        int vyska_coin = 45;
        int sirka_coin = 45;
        Timer coinTimer;

        Image ProtiHrac;
        int skoreProtiHrac = 0;
        int botX = 400;
        int botY = 300;
        int botSpeed = 5;
        int botSirka = 50;
        int botVyska = 50;

        bool konecHry = false;

        public GameScreen()
        {
            InitializeComponent();
            this.KeyPreview = true;

            // ZVUK 
            try
            {
                string zvukCesta = Path.Combine(Application.StartupPath, "money.wav");
                zvukMince = new System.Media.SoundPlayer(zvukCesta);
            }
            catch
            {
                
            }

            this.BackgroundImage = global::StartMenu.Properties.Resources.GameBackround;
            this.BackgroundImageLayout = ImageLayout.Stretch;

            Hrac = global::StartMenu.Properties.Resources.Hrac;
            coin = global::StartMenu.Properties.Resources.coin;
            ProtiHrac = global::StartMenu.Properties.Resources.ProtiHrac;

            this.Paint += new PaintEventHandler(PainEvent);

            if (timer1 != null)
            {
                timer1.Interval = 15;
                timer1.Tick += new EventHandler(TimerEvent);
                timer1.Start();
            }

            coinTimer = new Timer();
            coinTimer.Interval = 7000;
            coinTimer.Tick += new EventHandler(CoinTimerEvent);
            coinTimer.Start();

            GenerujNovouMinci();
        }

        private void TimerEvent(object sender, EventArgs e)
        {

            if (konecHry) return; 

            if (jdidoleva && poziceX > okraj)
                poziceX -= speed;
            if (jdipravo && poziceX < this.Width - sirka - okraj)
                poziceX += speed;
            if (jdihore && poziceY > okraj)
                poziceY -= speed;
            if (jdidolu && poziceY < this.Height - vyska - okraj)
                poziceY += speed;

            if (seznamMinci.Count > 0)
            {
                Rectangle hitboxHrac = new Rectangle(poziceX, poziceY, sirka, vyska);
                Rectangle hitboxBot = new Rectangle(botX, botY, botSirka, botVyska);
                Rectangle nejblizsiCoin = NajdiNejblizsiCoin();

                if (botX < nejblizsiCoin.X)
                    botX += botSpeed;
                else if (botX > nejblizsiCoin.X)
                    botX -= botSpeed;
                if (botY < nejblizsiCoin.Y)
                    botY += botSpeed;
                else if (botY > nejblizsiCoin.Y)
                    botY -= botSpeed;

                for (int i = seznamMinci.Count - 1; i >= 0; i--)
                {
                    if (hitboxHrac.IntersectsWith(seznamMinci[i]))
                    {
                        seznamMinci.RemoveAt(i);
                        skoreHrac++;
                        zvukMince.Play();

                        if (skoreHrac >= 10)
                            konecHry = true;

                        continue;
                    }

                    if (hitboxBot.IntersectsWith(seznamMinci[i]))
                    {
                        seznamMinci.RemoveAt(i);
                        skoreProtiHrac++;
                        zvukMince.Play();

                        if (skoreProtiHrac >= 10)
                            konecHry = true;
                    }
                }
            }

            jdidoleva = false; jdipravo = false; jdihore = false; jdidolu = false;

            this.Invalidate();

            if (konecHry)
            {
                if (timer1 != null) timer1.Stop();
                if (coinTimer != null) coinTimer.Stop();

                string zprava = skoreHrac >= 10 ? "WN" : "LOSE";
                Color barva = skoreHrac >= 10 ? Color.Green : Color.Red;

                OnKonecHry?.Invoke(zprava, barva);
            }

        }

        private void ZkusPrehratZvuk()
        {
            try
            {
                zvukMince?.Play();
            }
            catch { } 
        }

        //ovladaní 
        public void KeyJeDole(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left || e.KeyCode == Keys.A)
                jdidoleva = true;
            if (e.KeyCode == Keys.Right || e.KeyCode == Keys.D)
                jdipravo = true;
            if (e.KeyCode == Keys.Up || e.KeyCode == Keys.W)
                jdihore = true;
            if (e.KeyCode == Keys.Down || e.KeyCode == Keys.S)
                jdidolu = true;
        }

        public void KeyJeNahore(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left || e.KeyCode == Keys.A)
                jdidoleva = false;
            else if (e.KeyCode == Keys.Right || e.KeyCode == Keys.D)
                jdipravo = false;
            else if (e.KeyCode == Keys.Up || e.KeyCode == Keys.W)
                jdihore = false;
            else if (e.KeyCode == Keys.Down || e.KeyCode == Keys.S)
                jdidolu = false;
        }

        // ai na nalezeni coinu
        private Rectangle NajdiNejblizsiCoin()
        {
            Rectangle nejblizsi = seznamMinci[0];
            double nejkratsiVzdalenost = double.MaxValue;

            foreach (Rectangle mince in seznamMinci)
            {
                double dx = mince.X - botX;
                double dy = mince.Y - botY;
                double vzdalenost = (dx * dx) + (dy * dy);

                if (vzdalenost < nejkratsiVzdalenost)
                {
                    nejkratsiVzdalenost = vzdalenost;
                    nejblizsi = mince;
                }
            }
            return nejblizsi;
        }

        //mince shit
        private void GenerujNovouMinci()
        {
            int maxW = this.Width > 0 ? this.Width : 800;
            int maxH = this.Height > 0 ? this.Height : 600;

            int x = coinSpawn.Next(okraj, maxW - sirka_coin - okraj);
            int y = coinSpawn.Next(okraj, maxH - vyska_coin - okraj);

            seznamMinci.Add(new Rectangle(x, y, sirka_coin, vyska_coin));
        }

        private void CoinTimerEvent(object sender, EventArgs e)
        {
            GenerujNovouMinci();
        }

        //vykreslení oken
        private void PainEvent(object sender, PaintEventArgs e)
        {
            Graphics platno = e.Graphics;

            if (Hrac != null)
                platno.DrawImage(Hrac, poziceX, poziceY, sirka, vyska);

            if (ProtiHrac != null)
                platno.DrawImage(ProtiHrac, botX, botY, botSirka, botVyska);

            if (coin != null)
            {
                foreach (Rectangle m in seznamMinci)
                {
                    platno.DrawImage(coin, m.X, m.Y, m.Width, m.Height);
                }
            }

            using (Font pismo = new Font("Impact", 36, FontStyle.Bold))
            using (SolidBrush barva = new SolidBrush(Color.White))
            {
                string textSkore = $"Spongebob: {skoreHrac}  |  Krabs: {skoreProtiHrac}";
                platno.DrawString(textSkore, pismo, barva, 70, 25);
            }
        }
    }
}