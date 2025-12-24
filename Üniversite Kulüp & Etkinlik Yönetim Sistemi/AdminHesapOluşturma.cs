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
    public partial class AdminHesapOluşturma : Form
    {
        AdminManager adminManager = new AdminManager(new AdminDal());
        public AdminHesapOluşturma()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var password = textBox2.Text;
            var Confirmpassword = textBox3.Text;

            if (password == Confirmpassword)
            {
                var admin = new Admin.Concrete.Admin()
                {
                    Name = textBox1.Text,
                    Password = password
                };

                adminManager.Add(admin);

                MessageBox.Show("Başarılı Bir Şekilde Hesap Oluşturuldu","Bilgi",MessageBoxButtons.OK, MessageBoxIcon.Information);

                AdminLogin adminLogin = new AdminLogin();

                adminLogin.Show();

                this.Hide();
            }
            else
            {
                MessageBox.Show("Hesap Oluşturulamadı.Lütfen Şifrenizi Tekrar Doğru Giriniz", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

              
           
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            AdminLogin adminLogin = new AdminLogin();

            adminLogin.Show();

            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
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

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
