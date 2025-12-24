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
    public partial class UserLogin : Form
    {
        UserManager userManager = new UserManager(new UserDal());


        public UserLogin()
        {
            InitializeComponent();
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            var name = textBox1.Text;
            var password = textBox2.Text;
            var result = await userManager.GirisYap(name, password);


            if (result == true)
            {
                MessageBox.Show("Başarılı Bir Şekilde Giriş Yapıldı", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                UserMainMenu userMainMenu = new UserMainMenu();

                var user = await userManager.GetList();

                userMainMenu.Userid = user.Where(N=>N.UserName==name && N.Password==password).Select(N=>N.UserID).FirstOrDefault();

                userMainMenu.Show();

                this.Hide();
            }


            else MessageBox.Show("Giriş Yapılmadı Lütfen Tekrar Denetyin", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();

            form.Show();

            this.Hide();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            UserHesapOluşturma userHesap = new UserHesapOluşturma();

            userHesap.Show();

            this.Hide();
        }
    }
}
