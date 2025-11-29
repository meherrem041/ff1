using System.Collections.Generic;

namespace SesVermeSistemi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        int count = 0;   // ümumi verilən səslər
        int limit = 0;   // ümumi limit

        private void button1_Click(object sender, EventArgs e)
        {
            SəsVer(progressBar1);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SəsVer(progressBar2);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            SəsVer(progressBar3);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            SəsVer(progressBar4);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            SəsVer(progressBar5);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            SəsVer(progressBar6);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            SəsVer(progressBar7);
        }

        // *** DÜZƏLDİLMİŞ SƏSVER FUNKSIYASI ***
        private void SəsVer(ProgressBar bar)
        {
            // Hem ümumi səs limiti, həm də namizədin max limiti nəzərə alınır
            if (count < limit && bar.Value < bar.Maximum)
            {
                bar.Value++;
                count++;

                if (count == limit)
                    qalib_tapilmasi();
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            // Səs limiti təyin edilməsi
            if (maskedTextBox2.Text == "")
            {
                MessageBox.Show("Limit daxil edin!");
                return;
            }

            limit = int.Parse(maskedTextBox2.Text);

            progressBar1.Maximum = limit;
            progressBar2.Maximum = limit;
            progressBar3.Maximum = limit;
            progressBar4.Maximum = limit;
            progressBar5.Maximum = limit;
            progressBar6.Maximum = limit;
            progressBar7.Maximum = limit;

            progressBar1.Value = 0;
            progressBar2.Value = 0;
            progressBar3.Value = 0;
            progressBar4.Value = 0;
            progressBar5.Value = 0;
            progressBar6.Value = 0;
            progressBar7.Value = 0;

            count = 0;
        }

        // *** TAM DÜZƏLDİLMİŞ QALİB HESABLANMASI ***
        public void qalib_tapilmasi()
        {
            int a = progressBar1.Value;
            int b = progressBar2.Value;
            int c = progressBar3.Value;
            int d = progressBar4.Value;
            int e = progressBar5.Value;
            int f = progressBar6.Value;
            int g = progressBar7.Value;

            // Siyahını doldururuq
            List<int> scores = new List<int> { a, b, c, d, e, f, g };

            int max = scores.Max(); // ən böyük səs

            // Qaliblər
            List<string> qalibler = new List<string>();

            if (a == max) qalibler.Add(label1.Text);
            if (b == max) qalibler.Add(label2.Text);
            if (c == max) qalibler.Add(label3.Text);
            if (d == max) qalibler.Add(label4.Text);
            if (e == max) qalibler.Add(label5.Text);
            if (f == max) qalibler.Add(label6.Text);
            if (g == max) qalibler.Add(label7.Text);

            double faiz = (max * 100.0) / count;

            if (qalibler.Count == 1)
            {
                MessageBox.Show(
                    "Səsvermə başa çatdı!\n\n" +
                    "Qalib: " + qalibler[0] + "\n" +
                    "Səs sayı: " + max + "\n" +
                    "Faiz: " + faiz.ToString("0.00") + "%"
                );
            }
            else
            {
                string names = string.Join(", ", qalibler);

                MessageBox.Show(
                    "Səsvermə başa çatdı!\n\n" +
                    "Bərabərlik var!\n" +
                    "Namizədlər: " + names + "\n" +
                    "Səs sayı: " + max + "\n" +
                    "Faiz: " + faiz.ToString("0.00") + "%"
                );
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            // Sistem reset
            count = 0;
            limit = 0;

            progressBar1.Value = 0;
            progressBar2.Value = 0;
            progressBar3.Value = 0;
            progressBar4.Value = 0;
            progressBar5.Value = 0;
            progressBar6.Value = 0;
            progressBar7.Value = 0;

            maskedTextBox2.Text = "";

            MessageBox.Show("Sistem sıfırlandı!");
        }

        private void button10_Click(object sender, EventArgs e)
        {
            // Səsverməni dayandır
            button1.Enabled = false;
            button2.Enabled = false;
            button3.Enabled = false;
            button4.Enabled = false;
            button5.Enabled = false;
            button6.Enabled = false;
            button7.Enabled = false;

            MessageBox.Show("Səsvermə dayandırıldı!");
        }

        private void button11_Click(object sender, EventArgs e)
        {
            // Səsverməni aktiv et
            button1.Enabled = true;
            button2.Enabled = true;
            button3.Enabled = true;
            button4.Enabled = true;
            button5.Enabled = true;
            button6.Enabled = true;
            button7.Enabled = true;

            MessageBox.Show("Səsvermə yenidən aktivdir!");
        }

        private void button12_Click(object sender, EventArgs e)
        {
            if (count == 0)
            {
                MessageBox.Show("Hələ heç bir səs verilməyib!");
                return;
            }

            double faiz1 = (progressBar1.Value * 100.0) / count;
            double faiz2 = (progressBar2.Value * 100.0) / count;
            double faiz3 = (progressBar3.Value * 100.0) / count;
            double faiz4 = (progressBar4.Value * 100.0) / count;
            double faiz5 = (progressBar5.Value * 100.0) / count;
            double faiz6 = (progressBar6.Value * 100.0) / count;
            double faiz7 = (progressBar7.Value * 100.0) / count;

            MessageBox.Show(
                label1.Text + ": " + faiz1.ToString("0.00") + "%\n" +
                label2.Text + ": " + faiz2.ToString("0.00") + "%\n" +
                label3.Text + ": " + faiz3.ToString("0.00") + "%\n" +
                label4.Text + ": " + faiz4.ToString("0.00") + "%\n" +
                label5.Text + ": " + faiz5.ToString("0.00") + "%\n" +
                label6.Text + ": " + faiz6.ToString("0.00") + "%\n" +
                label7.Text + ": " + faiz7.ToString("0.00") + "%"
            );
        }

        private void maskedTextBox2_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void richTextBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
