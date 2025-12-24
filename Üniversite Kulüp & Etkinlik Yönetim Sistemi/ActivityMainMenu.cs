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
    public partial class ActivityMainMenu : Form
    {
        ActivityManager activityManager = new ActivityManager(new ActivityDal());
        public ActivityMainMenu()
        {
            InitializeComponent();
        }

        private async void ActivityMainMenu_Load(object sender, EventArgs e)
        {
            var list = await activityManager.GetList();

            dataGridView1.DataSource = list.ToList();
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            var id = textBox1.Text;

            var entity = await activityManager.GetById(id);

            List<Activity> clublist = new List<Activity>();

            clublist.Add(entity);
            dataGridView1.DataSource = clublist;
        }

        private async void button2_Click(object sender, EventArgs e)
        {
            var values = await activityManager.GetById(textBox1.Text);
            activityManager.Delete(values);

            MessageBox.Show("Başarılı Bir Şekilde Silindi", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ActivityUpdate activityUpdate = new ActivityUpdate();

            activityUpdate.Id = textBox1.Text;

            activityUpdate.Show();

            this.Hide();
        }

        private void dataGridView1_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            int secilen = dataGridView1.SelectedCells[0].RowIndex;

            textBox1.Text = dataGridView1.Rows[secilen].Cells[0].Value.ToString();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            ActivityAdd activity = new ActivityAdd();

            activity.Show();

            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            AdminMainMenu adminMainMenu = new AdminMainMenu();

            adminMainMenu.Show();

            this.Hide();
        }
    }
}
