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
    public partial class UserMainMenu : Form
    {
        AnnouncementsManager announcementsManager = new AnnouncementsManager(new AnnouncementsDal());

        ClubManager clubManager = new ClubManager(new ClubDal());

        ActivityManager activityManager = new ActivityManager(new ActivityDal());

        UserClubManager userClubManager = new UserClubManager(new UserClubDal());

        public string Userid = " ";
        public UserMainMenu()
        {
            InitializeComponent();
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            var list = await announcementsManager.GetList();

            dataGridView1.DataSource = list;


        }

        private async void UserMainMenu_Load(object sender, EventArgs e)
        {
            var clublist = await clubManager.GetList();

            comboBox1.DisplayMember = "Name";
            comboBox1.ValueMember = "ClubId";

            comboBox1.DataSource = clublist;
        }

        private async void button2_Click(object sender, EventArgs e)
        {
            var list = await clubManager.GetList();

            dataGridView1.DataSource = list;
        }

        private async void button3_Click(object sender, EventArgs e)
        {
            var list = await activityManager.GetList();

            dataGridView1.DataSource = list;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();

            form1.Show();

            this.Hide();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            UserClubList userClubList = new UserClubList();

            userClubList.Userid = Userid;

            userClubList.Show();

            this.Hide();
        }

        private async void button6_Click(object sender, EventArgs e)
        {
            var userclub = new UserClub()
            {
                UserId = Userid,
                ClubId = comboBox1.SelectedValue.ToString()
            };

            userClubManager.Add(userclub);

            MessageBox.Show("Başarılı Bir Şekilde Gruba Eklendiniz","Bilgi",MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
