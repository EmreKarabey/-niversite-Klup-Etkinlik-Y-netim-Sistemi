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
    public partial class UserHesapOluşturma : Form
    {
        UserManager userManager = new UserManager(new UserDal());
        public UserHesapOluşturma()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var password = textBox2.Text;
            var Confirmpassword = textBox3.Text;

            if (password == Confirmpassword)
            {
                var user = new User()
                {
                    UserName = textBox1.Text,
                    Password = password
                };

                userManager.Add(user);

                MessageBox.Show("Başarılı Bir Şekilde Hesap Oluşturuldu", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                UserLogin userLogin = new UserLogin();

                userLogin.Show();

                this.Hide();
            }
            else
            {
                MessageBox.Show("Hesap Oluşturulamadı.Lütfen Şifrenizi Tekrar Doğru Giriniz", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            UserLogin userLogin = new UserLogin();

            userLogin.Show();

            this.Hide();
        }
    }
}
