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
    public partial class ClubMainMenu : Form
    {
        public ClubMainMenu()
        {
            InitializeComponent();
        }
        ClubManager clubManager = new ClubManager(new ClubDal());
        private void groupBox1_Enter(object sender, EventArgs e)
        {
            
        }

        private async void ClubMainMenu_Load(object sender, EventArgs e)
        {
            var list = await clubManager.GetList();

            dataGridView1.DataSource = list.ToList();
        }

        private void dataGridView1_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            int secilen = dataGridView1.SelectedCells[0].RowIndex;

            textBox1.Text = dataGridView1.Rows[secilen].Cells[0].Value.ToString();
        }

        private async void button2_Click(object sender, EventArgs e)
        {
            var values = await clubManager.GetById(textBox1.Text);
            clubManager.Delete(values);

            MessageBox.Show("Başarılı Bir Şekilde Silindi", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            AdminMainMenu adminMainMenu = new AdminMainMenu();

            adminMainMenu.Show();

            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ClubUpdate clubUpdate = new ClubUpdate();

            clubUpdate.ClubId = textBox1.Text;

            clubUpdate.Show();

            this.Hide();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private async void button1_Click(object sender, EventArgs e)
        {
            var id = textBox1.Text;

            var entity = await clubManager.GetById(id);

            List<Club> clublist = new List<Club>();

            clublist.Add(entity);
            dataGridView1.DataSource = clublist;
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            ClubAdd clubAdd = new ClubAdd();

            clubAdd.Show();

            this.Hide();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
