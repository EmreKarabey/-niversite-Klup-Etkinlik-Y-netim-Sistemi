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
using DataAccessLayer.Abstract;
using DataAccessLayer.Concrete;

namespace Üniversite_Kulüp___Etkinlik_Yönetim_Sistemi
{
    public partial class ActivityAdd : Form
    {
        ClubManager clubManager = new ClubManager(new ClubDal());
        ActivityManager activityManager = new ActivityManager(new ActivityDal());
        public ActivityAdd()
        {
            InitializeComponent();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            ActivityMainMenu activityMainMenu = new ActivityMainMenu();

            activityMainMenu.Show();

            this.Hide();
        }

        private async void ActivityAdd_Load(object sender, EventArgs e)
        {
            var clublist = await clubManager.GetList();

            comboBox1.DisplayMember = "Name";
            comboBox1.ValueMember = "ClubId";
            comboBox1.DataSource = clublist;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var activity = new Activity()
            {
                Name = textBox1.Text,
                Location = textBox2.Text,
                KlupId = comboBox1.SelectedValue.ToString(),
                Description = richTextBox1.Text
            };

            activityManager.Add(activity);

            MessageBox.Show("Başarılı Bir Şekilde Eklendi", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
