using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ogulcanozenZikirMatik
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        double sayı = 0;

        private void button1_Click(object sender, EventArgs e)
        {
            sayı++;
            lblZikir.Text = sayı.ToString();

            if (sayı == 99999999999999)
            {
                lblZikir.Text = "0";
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

            this.MaximumSize = new System.Drawing.Size(232, 214);
        }


        private void btnBilgi_Click(object sender, EventArgs e)
        {
            Process.Start("https://github.com/mehmetogulcanozen");
            MessageBox.Show("Yapımcı Ogulcan Özen, Açılan web sayfasında daha çok projeye ulaşabilirsiniz.", "Zikirmatik Bilgi");
            MessageBox.Show("la ilahe illallah", "Zikirm Bilgi");

        }

        private void btnGeceModu_Click(object sender, EventArgs e)
        {
            panel1.BackColor = System.Drawing.ColorTranslator.FromHtml("#1B1D1F");
            btnZikir.BackColor = System.Drawing.ColorTranslator.FromHtml("#3F3F41");
            btnSabahModu.BackColor = System.Drawing.ColorTranslator.FromHtml("#3F3F41");
            btnGeceModu.BackColor = System.Drawing.ColorTranslator.FromHtml("#3F3F41");
            btnBilgi.BackColor = System.Drawing.ColorTranslator.FromHtml("#3F3F41");
            lblZikir.BackColor = System.Drawing.ColorTranslator.FromHtml("#3F3F41");
            lblZikir.ForeColor = Color.White;
        }

        private void btnSabahModu_Click(object sender, EventArgs e)
        {
            panel1.BackColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
            btnZikir.BackColor = System.Drawing.ColorTranslator.FromHtml("#007ACC");
            btnSabahModu.BackColor = System.Drawing.ColorTranslator.FromHtml("#007ACC");
            btnGeceModu.BackColor = System.Drawing.ColorTranslator.FromHtml("#007ACC");
            btnBilgi.BackColor = System.Drawing.ColorTranslator.FromHtml("#007ACC");
            lblZikir.BackColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
            lblZikir.ForeColor = Color.Black;
        }
    }
}
