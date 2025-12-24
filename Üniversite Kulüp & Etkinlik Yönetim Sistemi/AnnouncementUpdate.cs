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
    public partial class AnnouncementUpdate : Form
    {
        public string Id;

        AnnouncementsManager announcementsManager = new AnnouncementsManager(new AnnouncementsDal());
        public AnnouncementUpdate()
        {
            InitializeComponent();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            AnnouncementsMainMenu announcementsMainMenu = new AnnouncementsMainMenu();

            announcementsMainMenu.Show();

            this.Hide();
        }

        private async void AnnouncementUpdate_Load(object sender, EventArgs e)
        {
            var entity = await announcementsManager.GetById(Id);

            richTextBox1.Text = entity.Descrption;
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            var entity = await announcementsManager.GetById(Id);

            entity.Descrption = richTextBox1.Text;

            announcementsManager.Update(entity);

            MessageBox.Show("Başarılı Bir Şekilde Güncellendi", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
