using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BusinessLayer.Concrete;
using DataAccessLayer.Concrete;

namespace Üniversite_Kulüp___Etkinlik_Yönetim_Sistemi
{
    public partial class ClubUpdate : Form
    {
        public string ClubId;

        ClubManager clubManager = new ClubManager(new ClubDal());
        public ClubUpdate()
        {
            InitializeComponent();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            ClubMainMenu clubMainMenu = new ClubMainMenu();

            clubMainMenu.Show();

            this.Hide();
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            var club = await clubManager.GetById(ClubId);

            club.Name = textBox1.Text;

            club.Description = richTextBox1.Text;

            clubManager.Update(club);

            MessageBox.Show("Başarılı Bir Şekilde Güncellendi", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private async void ClubUpdate_Load(object sender, EventArgs e)
        {
            var club = await clubManager.GetById(ClubId);

            textBox1.Text = club.Name;

            richTextBox1.Text = club.Description;



        }
    }
}
