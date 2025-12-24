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
    public partial class AdminLogin : Form
    {
        AdminManager adminManager = new AdminManager(new AdminDal());

        public AdminLogin()
        {
            InitializeComponent();
        }

        private void AdminLogin_Load(object sender, EventArgs e)
        {

        }

        private async void button1_Click(object sender, EventArgs e)
        {
            var name = textBox1.Text;

            var password = textBox2.Text;

            var result = await adminManager.GirisYap(name,password);

            if (result == false) MessageBox.Show("Giriş Yapılmadı Lütfen Tekrar Denetyin","Bilgi",MessageBoxButtons.OK,MessageBoxIcon.Error);

            else MessageBox.Show("Başarılı Bir Şekilde Giriş Yapıldı", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

            AdminMainMenu admin = new AdminMainMenu();

            admin.Show();

            this.Hide();

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();

            form1.Show();

            this.Hide();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            AdminHesapOluşturma adminHesapOluşturma = new AdminHesapOluşturma();

            adminHesapOluşturma.Show();
            this.Hide();
        }
    }
}
