using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Симулятор_учителя
{
    public partial class Form1 : Form
    {
        Timer timer1, timer2, timer3, timer4, timer5, timer6, timer7, timer8, timer9, timerEduApp, timerQuestion, timerYouTube;
        int a = 0, b = 0, c = 0, d = 0, e = 0, f = 0, g = 0, h = 0, i = 0, j = 0;
        Random rand = new Random();

        private void button7_Click(object sender, EventArgs e)
        {
            f = Convert.ToInt32(label14.Text);
            if (f >= 5000)
            {
                label20.Visible = false;
                a = Convert.ToInt32(label10.Text);
                b = Convert.ToInt32(label11.Text);
                c = Convert.ToInt32(label12.Text);
                d = Convert.ToInt32(label13.Text);
                g = Convert.ToInt32(label15.Text);
                h = Convert.ToInt32(label16.Text);
                i = Convert.ToInt32(label17.Text);
                j = Convert.ToInt32(label18.Text);
                a -= 5; b -= 10; c += 5; d += 100; f -= 5000; h += 1; j += 50;
                if (a < 0) label10.Text = "0";
                else
                    label10.Text = a.ToString();
                if (b < 0) label11.Text = "0";
                else
                    label11.Text = b.ToString();
                if (c > 100) label12.Text = "100";
                else label12.Text = c.ToString();
                if (d > 10000) label13.Text = "10000";
                else label13.Text = d.ToString();
                label14.Text = f.ToString();
                if (h > 100) label16.Text = "100";
                else label16.Text = h.ToString();
                if (j < 0) label18.Text = "0";
                else label18.Text = j.ToString();
            }
            else
            {
                label20.ForeColor = Color.Red;
                label20.Text = "Недостаточно денег!";
                label20.Visible = true;
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            f = Convert.ToInt32(label14.Text);
            if (f >= 5)
            {
                label20.Visible = false;
                a = Convert.ToInt32(label10.Text);
                b = Convert.ToInt32(label11.Text);
                c = Convert.ToInt32(label12.Text);
                d = Convert.ToInt32(label13.Text);
                g = Convert.ToInt32(label15.Text);
                h = Convert.ToInt32(label16.Text);
                i = Convert.ToInt32(label17.Text);
                j = Convert.ToInt32(label18.Text);
                a += 5; b -= 20; c += 50; d += 50; f -= 5; g -= 1; h += 1; i += 5;
                if (a > 100) label10.Text = "100";
                else
                    label10.Text = a.ToString();
                if (b < 0) label11.Text = "0";
                else
                    label11.Text = b.ToString();
                if (c > 100) label12.Text = "100";
                else label12.Text = c.ToString();
                if (d > 10000) label13.Text = "10000";
                else label13.Text = d.ToString();
                label14.Text = f.ToString();
                if (g < 0) label15.Text = "0";
                else label15.Text = g.ToString();
                if (h > 100) label16.Text = "100";
                else label16.Text = h.ToString();
                if (i < 0) label17.Text = "0";
                else label17.Text = i.ToString();
            }
            else
            {
                label20.ForeColor = Color.Red;
                label20.Text = "Недостаточно денег!";
                label20.Visible = true;
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            a = Convert.ToInt32(label10.Text);
            b = Convert.ToInt32(label11.Text);
            c = Convert.ToInt32(label12.Text);
            d = Convert.ToInt32(label13.Text);
            g = Convert.ToInt32(label15.Text);
            h = Convert.ToInt32(label16.Text);
            a -= 10; b -= 20; c += 20; d += 10; g += 5; h += 1;
            if (a < 0) label10.Text = "0";
            else
                label10.Text = a.ToString();
            if (b < 0) label11.Text = "0";
            else
                label11.Text = b.ToString();
            if (c > 100) label12.Text = "100";
            else label12.Text = c.ToString();
            if (d > 10000) label13.Text = "10000";
            else label13.Text = d.ToString();
            if (g > 100) label15.Text = "100";
            else label15.Text = g.ToString();
            if (h > 100) label16.Text = "100";
            else label16.Text = h.ToString();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            a = Convert.ToInt32(label10.Text);
            if (a >= 25)
            {
                label20.Visible = false;
                b = Convert.ToInt32(label11.Text);
                c = Convert.ToInt32(label12.Text);
                d = Convert.ToInt32(label13.Text);
                f = Convert.ToInt32(label14.Text);
                g = Convert.ToInt32(label15.Text);
                h = Convert.ToInt32(label16.Text);
                i = Convert.ToInt32(label17.Text);
                j = Convert.ToInt32(label18.Text);
                a -= 25; b -= 30; c += 15; d += 50; f += 20000; g -= 15; h += 25; i -= 25; j += 5;
                if (a < 0) label10.Text = "0";
                else
                    label10.Text = a.ToString();
                if (b < 0) label11.Text = "0";
                else
                    label11.Text = b.ToString();
                if (c > 100) label12.Text = "100";
                else label12.Text = c.ToString();
                if (d > 10000) label13.Text = "10000";
                else label13.Text = d.ToString();
                label14.Text = f.ToString();
                if (g < 0) label15.Text = "0";
                else label15.Text = g.ToString();
                if (h > 100) label16.Text = "100";
                else label16.Text = h.ToString();
                if (i < 0) label17.Text = "0";
                else label17.Text = i.ToString();
                if (j < 0) label18.Text = "0";
                else label18.Text = j.ToString();
            }
            else
            {
                label20.ForeColor = Color.Red;
                label20.Text = "Вы слишком устали, чтобы создавать игры!";
                label20.Visible = true;
            }
        }

        private void button12_Click(object sender, EventArgs e)
        {
            j = Convert.ToInt32(label18.Text);
            j ++;
            label18.Text = j.ToString();
            button12.Visible = false;
            timerEduApp.Start();
        }

        private void button13_Click(object sender, EventArgs e)
        {
            d = Convert.ToInt32(label13.Text);
            d += 50;
            label13.Text = d.ToString();
            button13.Visible = false;
        }

        private void button14_Click(object sender, EventArgs e)
        {
            c = Convert.ToInt32(label12.Text);
            c += 20;
            label12.Text = c.ToString();
            label20.ForeColor = Color.Green;
            label20.Text = "Вам очень понравилось это видео";
            label20.Visible = true;
            button14.Visible = false;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            f = Convert.ToInt32(label14.Text);
            if (f >= 5000)
            {
                label20.Visible = false;
                a = Convert.ToInt32(label10.Text);
                b = Convert.ToInt32(label11.Text);
                c = Convert.ToInt32(label12.Text);
                d = Convert.ToInt32(label13.Text);
                g = Convert.ToInt32(label15.Text);
                h = Convert.ToInt32(label16.Text);
                i = Convert.ToInt32(label17.Text);
                j = Convert.ToInt32(label18.Text);
                a -= 15; b -= 25; c += 10; d += 100; f -= 5000; g += 50; h += 25; i += 25; j += 15;
                if (a < 0) label10.Text = "0";
                else
                    label10.Text = a.ToString();
                if (b < 0) label11.Text = "0";
                else
                    label11.Text = b.ToString();
                if (c > 100) label12.Text = "100";
                else label12.Text = c.ToString();
                if (d > 10000) label13.Text = "10000";
                else label13.Text = d.ToString();
                label14.Text = f.ToString();
                if (g > 100) label15.Text = "100";
                else label15.Text = g.ToString();
                if (h > 100) label16.Text = "100";
                else label16.Text = h.ToString();
                if (i < 0) label17.Text = "0";
                else label17.Text = i.ToString();
                if (j < 0) label18.Text = "0";
                else label18.Text = j.ToString();
            }
            else
            {
                label20.ForeColor = Color.Red;
                label20.Text = "Недостаточно денег!";
                label20.Visible = true;
            }
        }

        private void button11_Click(object sender, EventArgs e)
        {
            f = Convert.ToInt32(label14.Text);
            if (f >= 3000)
            {
                label20.Visible = false;
                a = Convert.ToInt32(label10.Text);
                b = Convert.ToInt32(label11.Text);
                c = Convert.ToInt32(label12.Text);
                d = Convert.ToInt32(label13.Text);
                g = Convert.ToInt32(label15.Text);
                h = Convert.ToInt32(label16.Text);
                i = Convert.ToInt32(label17.Text);
                a -= 10; b -= 10; c += 50; d += 10; f -= 3000; g -= 5; h += 5; i += 1;
                if (a < 0) label10.Text = "0";
                else
                    label10.Text = a.ToString();
                if (b < 0) label11.Text = "0";
                else
                    label11.Text = b.ToString();
                if (c > 100) label12.Text = "100";
                else label12.Text = c.ToString();
                if (d > 10000) label13.Text = "10000";
                else label13.Text = d.ToString();
                label14.Text = f.ToString();
                if (g < 0) label15.Text = "0";
                else label15.Text = g.ToString();
                if (h > 100) label16.Text = "100";
                else label16.Text = h.ToString();
                if (i < 0) label17.Text = "0";
                else label17.Text = i.ToString();
            }
            else
            {
                label20.ForeColor = Color.Red;
                label20.Text = "Недостаточно денег!";
                label20.Visible = true;
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            f = Convert.ToInt32(label14.Text);
            if (f >= 250)
            {
                label20.Visible = false;
                b = Convert.ToInt32(label11.Text);
                c = Convert.ToInt32(label12.Text);
                d = Convert.ToInt32(label13.Text);
                g = Convert.ToInt32(label15.Text);
                h = Convert.ToInt32(label16.Text);
                i = Convert.ToInt32(label17.Text);
                j = Convert.ToInt32(label18.Text);
                b += 10; c += 50; d -= 10; f -= 250; g -= 5; h += 5; i -= 2; j -= 5;
                if (b < 0) label11.Text = "0";
                else
                    label11.Text = b.ToString();
                if (c > 100) label12.Text = "100";
                else label12.Text = c.ToString();
                if (d < 0) label13.Text = "0";
                else label13.Text = d.ToString();
                label14.Text = f.ToString();
                if (g < 0) label15.Text = "0";
                else label15.Text = g.ToString();
                if (h > 100) label16.Text = "100";
                else label16.Text = h.ToString();
                if (i < 0) label17.Text = "0";
                else label17.Text = i.ToString();
                if (j < 0) label18.Text = "0";
                else label18.Text = j.ToString();
            }
            else
            {
                label20.ForeColor = Color.Red;
                label20.Text = "Недостаточно денег!";
                label20.Visible = true;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            f = Convert.ToInt32(label14.Text);
            if (f >= 500)
            {
                label20.Visible = false;
                b = Convert.ToInt32(label11.Text);
                c = Convert.ToInt32(label12.Text);
                f = Convert.ToInt32(label14.Text);
                g = Convert.ToInt32(label15.Text);
                b += 25; c += 25; f -= 500; g += 5;
                if (b > 100) label11.Text = "100";
                else
                    label11.Text = b.ToString();
                if (c > 100) label12.Text = "100";
                else label12.Text = c.ToString();
                label14.Text = f.ToString();
                if (g > 100) label15.Text = "100";
                else label15.Text = g.ToString();
            }
            else
            {
                label20.ForeColor = Color.Red;
                label20.Text = "Недостаточно денег!";
                label20.Visible = true;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            f = Convert.ToInt32(label14.Text);
            if (f >= 1500)
            {
                label20.Visible = false;
                b = Convert.ToInt32(label11.Text);
                c = Convert.ToInt32(label12.Text);
                d = Convert.ToInt32(label13.Text);
                g = Convert.ToInt32(label15.Text);
                i = Convert.ToInt32(label17.Text);
                b += 50; c += 50; d += 5; f -= 1500; g += 10; i++;
                if (b > 100) label11.Text = "100";
                else label11.Text = b.ToString();
                if (c > 100) label12.Text = "100";
                else label12.Text = c.ToString();
                if (d > 10000) label13.Text = "10000";
                else label13.Text = d.ToString();
                label14.Text = f.ToString();
                if (g > 100) label15.Text = "100";
                else label15.Text = g.ToString();
                if (i > 500) label17.Text = "500";
                else label17.Text = i.ToString();
            }
            else
            {
                label20.ForeColor = Color.Red;
                label20.Text = "Недостаточно денег!";
                label20.Visible = true;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            f = Convert.ToInt32(label14.Text);
            if (f >= 300)
            {
                label20.Visible = false;
                a = Convert.ToInt32(label10.Text);
                b = Convert.ToInt32(label11.Text);
                c = Convert.ToInt32(label12.Text);
                d = Convert.ToInt32(label13.Text);
                g = Convert.ToInt32(label15.Text);
                h = Convert.ToInt32(label16.Text);
                i = Convert.ToInt32(label17.Text);
                j = Convert.ToInt32(label18.Text);
                a -= 2; b -= 10; c += 20; d += 5; f -= 300; g -= 10; h += 5; i -= 5; j -= 5;
                if (a < 0) label10.Text = "0";
                else
                    label10.Text = a.ToString();
                if (b < 0) label11.Text = "0";
                else
                    label11.Text = b.ToString();
                if (c > 100) label12.Text = "100";
                else label12.Text = c.ToString();
                if (d > 10000) label13.Text = "10000";
                else label13.Text = d.ToString();
                label14.Text = f.ToString();
                if (g < 0) label15.Text = "0";
                else label15.Text = g.ToString();
                if (h > 100) label16.Text = "100";
                else label16.Text = h.ToString();
                if (i < 0) label17.Text = "0";
                else label17.Text = i.ToString();
                if (j < 0) label18.Text = "0";
                else label18.Text = j.ToString();
            }
            else
            {
                label20.ForeColor = Color.Red;
                label20.Text = "Недостаточно денег!";
                label20.Visible = true;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            a = Convert.ToInt32(label10.Text);
            if (a <= 95)
            {
                label20.Visible = false;
                b = Convert.ToInt32(label11.Text);
                c = Convert.ToInt32(label12.Text);
                g = Convert.ToInt32(label15.Text);
                h = Convert.ToInt32(label16.Text);
                i = Convert.ToInt32(label17.Text);
                j = Convert.ToInt32(label18.Text);
                a += 5; b -= 5; c += 5; g += 10; h -= 10; i--; j--;
                if (a > 100) label10.Text = "100";
                else
                    label10.Text = a.ToString();
                if (b < 0) label11.Text = "0";
                else
                    label11.Text = b.ToString();
                if (c > 100) label12.Text = "100";
                else label12.Text = c.ToString();
                if (g > 100) label15.Text = "100";
                else label15.Text = g.ToString();
                if (h < 0) label16.Text = "0";
                else label16.Text = h.ToString();
                if (i < 0) label17.Text = "0";
                else label17.Text = i.ToString();
                if (j < 0) label18.Text = "0";
                else label18.Text = j.ToString();
            }
            else
            {
                label20.ForeColor = Color.Green;
                label20.Text = "Вы достаточно выспались!";
                label20.Visible = true;
            }
        }

        public Form1()
        {
            timer1 = new Timer();
            timer1.Interval = 2000;
            timer1.Tick += Dream;
            timer1.Start();
            timer2 = new Timer();
            timer2.Interval = 5000;
            timer2.Tick += Starve;
            timer2.Start();
            timer3 = new Timer();
            timer3.Interval = 10000;
            timer3.Tick += Boring;
            timer3.Start();
            timer4 = new Timer();
            timer4.Interval = 60000;
            timer4.Tick += Respect;
            timer4.Start();
            timer5 = new Timer();
            timer5.Interval = 30000;
            timer5.Tick += Money;
            timer5.Start();
            timer6 = new Timer();
            timer6.Interval = 20000;
            timer6.Tick += Health;
            timer6.Start();
            timer7 = new Timer();
            timer7.Interval = 15000;
            timer7.Tick += Lazy;
            timer7.Start();
            timer8 = new Timer();
            timer8.Interval = 120000;
            timer8.Tick += Strength;
            timer8.Start();
            timer9 = new Timer();
            timer9.Interval = 60000;
            timer9.Tick += Marks;
            timer9.Start();
            timerEduApp = new Timer();
            timerEduApp.Interval = rand.Next(1000, 1500);
            timerEduApp.Tick += Postcard;
            timerEduApp.Start();
            timerQuestion = new Timer();
            timerQuestion.Interval = rand.Next(2000, 5000);
            timerQuestion.Tick += Question;
            timerQuestion.Start();
            timerYouTube = new Timer();
            timerYouTube.Interval = rand.Next(10000, 20000);
            timerYouTube.Tick += YouTube;
            timerYouTube.Start();

            InitializeComponent();
        }

        private void Dream(object sender, EventArgs e)
        {
            a = Convert.ToInt32(label10.Text);
            a --;
            if (a < 0) label10.Text = "0";
            else
            label10.Text = a.ToString();
        }
        private void Starve(object sender, EventArgs e)
        {
            label20.Visible = false;
            b = Convert.ToInt32(label11.Text);
            b-=2;
            if (b < 0) label11.Text = "0";
            else
            label11.Text = b.ToString();
        }
        private void Boring(object sender, EventArgs e)
        {
            c = Convert.ToInt32(label12.Text);
            c--;
            label12.Text = c.ToString();
        }
        private void Respect(object sender, EventArgs e)
        {
            d = Convert.ToInt32(label13.Text);
            d--;
            label13.Text = d.ToString();
        }
        private void Money(object sender, EventArgs e)
        {
            f = Convert.ToInt32(label14.Text);
            if (f < 50) label14.Text = "0";
            else {
            f -= 50;
            label14.Text = f.ToString();
        }
        }
        private void Health(object sender, EventArgs e)
        {
            g = Convert.ToInt32(label15.Text);
            g-=5;
            if (g < 0) label15.Text = "0";
            else 
            label15.Text = g.ToString();
        }
        private void Lazy(object sender, EventArgs e)
        {
            h = Convert.ToInt32(label16.Text);
            h+=2;
            label16.Text = h.ToString();
        }
        private void Strength(object sender, EventArgs e)
        {
            i = Convert.ToInt32(label17.Text);
            i-=3;
            label17.Text = i.ToString();
        }
        private void Marks(object sender, EventArgs e)
        {
            j = Convert.ToInt32(label18.Text);
            j-=3;
            label18.Text = j.ToString();
        }
        private void Postcard(object sender, EventArgs e)
        {
            if (button12.Visible == false) button12.Visible = true;
            else button12.Visible = false;
        }
        private void Question(object sender, EventArgs e)
        {
            if (button13.Visible == false) button13.Visible = true;     
            else
            {
                d = Convert.ToInt32(label13.Text);
                d -= 50;
                label13.Text = d.ToString();
                button13.Visible = false;
            }
        }
        private void YouTube(object sender, EventArgs e)
        {
            if (button14.Visible == false) button14.Visible = true;
            else button14.Visible = false;
        }
    }
}
