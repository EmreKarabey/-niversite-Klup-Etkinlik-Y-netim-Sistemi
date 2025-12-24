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
    public partial class ActivityUpdate : Form
    {
        public string Id;
        ActivityManager activityManager = new ActivityManager(new ActivityDal());
        ClubManager clubManager = new ClubManager(new ClubDal());
        public ActivityUpdate()
        {
            InitializeComponent();
        }

        private async void ActivityUpdate_Load(object sender, EventArgs e)
        {
            var clublist = await clubManager.GetList();

            comboBox1.DisplayMember = "Name";
            comboBox1.ValueMember = "ClubId";
            comboBox1.DataSource = clublist;

            var entity = await activityManager.GetById(Id);

            textBox1.Text = entity.Name;

            textBox2.Text = entity.Location;

            comboBox1.Text = entity.KlupId;

            richTextBox1.Text = entity.Description;

            textBox3.Text = entity.ActivityID;

          
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            var entity = await activityManager.GetById(Id);

            entity.Name = textBox1.Text;
            entity.Location = textBox2.Text;
            entity.Description = richTextBox1.Text;

            var klup = await clubManager.GetById(comboBox1.Text);
            if (klup == null)
            {
                var klupname = await clubManager.GetList();

                entity.KlupId = comboBox1.SelectedValue.ToString();
            }
            else entity.KlupId = klup.ClubId;

            activityManager.Update(entity);

            MessageBox.Show("Başarılı Bir Şekilde Güncellendi", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

            ActivityMainMenu activityMainMenu = new ActivityMainMenu();

            activityMainMenu.Show();

            this.Hide();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            ActivityMainMenu activityMainMenu = new ActivityMainMenu();

            activityMainMenu.Show();

            this.Hide();
        }
    }
}
