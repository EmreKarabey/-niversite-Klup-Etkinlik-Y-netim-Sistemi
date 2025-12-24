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
    public partial class UserClubList : Form
    {
        UserClubManager clubManager = new UserClubManager(new UserClubDal());
        public UserClubList()
        {
            InitializeComponent();
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        public string Userid;
        private async void UserClubList_Load(object sender, EventArgs e)
        {
            var userclublist = await clubManager.GetList(); 

            dataGridView1.DataSource = userclublist.Where(n=>n.UserId==Userid).ToList();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
