using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using BusinessLayer.Concrete;
using DataAccessLayer.Concrete;

namespace Üniversite_Kulüp___Etkinlik_Yönetim_Sistemi
{
    public partial class AdminMainMenu : Form
    {
        AnnouncementsManager announcementsManager = new AnnouncementsManager(new AnnouncementsDal());

        ClubManager clubManager = new ClubManager(new ClubDal());

        ActivityManager activityManager = new ActivityManager(new ActivityDal());
        public AdminMainMenu()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            ClubMainMenu club = new ClubMainMenu();

            club.Show();

            this.Hide();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            ActivityMainMenu activityMainMenu = new ActivityMainMenu();

            activityMainMenu.Show();

            this.Hide();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            AnnouncementsMainMenu announcementsMainMenu = new AnnouncementsMainMenu();

            announcementsMainMenu.Show();

            this.Hide();
        }

        private async void AdminMainMenu_Load(object sender, EventArgs e)
        {
            var clublist = await clubManager.GetList();
            var announcementlist = await announcementsManager.GetList();
            var activitylist = await activityManager.GetList();

            label8.Text = clublist.Count.ToString();
            label9.Text = activitylist.Count.ToString();
            label10.Text = announcementlist.Count.ToString();

            chart1.Series["Toplam Sayı"].Points.AddXY("Klup", clublist.Count);
            chart1.Series["Toplam Sayı"].Points.AddXY("Etkinlik", activitylist.Count);
            chart1.Series["Toplam Sayı"].Points.AddXY("Duyuru", announcementlist.Count);
        }

        private void label11_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();

            form1.Show();

            this.Hide();
        }

        private void chart1_Click(object sender, EventArgs e)
        {

        }
    }
}
