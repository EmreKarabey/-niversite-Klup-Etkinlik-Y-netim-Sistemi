using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Admin.Concrete;
using BusinessLayer.Concrete;
using DataAccessLayer.Concrete;

namespace Üniversite_Kulüp___Etkinlik_Yönetim_Sistemi
{
    public partial class ClubAdd : Form
    {
        ClubManager clubManager = new ClubManager(new ClubDal());
        public ClubAdd()
        {
            InitializeComponent();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            ClubMainMenu clubMainMenu = new ClubMainMenu();

            clubMainMenu.Show();

            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var club = new Club()
            {
                Name = textBox1.Text,
                Description = richTextBox1.Text
            };

            clubManager.Add(club);

            MessageBox.Show("Başarılı Bir Şekilde Eklendi","Bilgi",MessageBoxButtons.OK,MessageBoxIcon.Information);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
