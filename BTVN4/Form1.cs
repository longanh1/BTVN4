using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTVN4
{
    public partial class frmListViewDemo : Form
    {
        public frmListViewDemo()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string last = txtLast.Text.Trim();
            string first = txtFirst.Text.Trim();
            string phone = txtPhone.Text.Trim();

            if (last == "" || first == "")
            {
                MessageBox.Show("Vui lòng nhập Last Name và First Name!");
                return;
            }

            ListViewItem item = new ListViewItem(last);
            item.SubItems.Add(first);
            item.SubItems.Add(phone);

            lvSV.Items.Add(item);

            txtLast.Clear();
            txtFirst.Clear();
            txtPhone.Clear();
            txtLast.Focus();

        }

        private void lvSV_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvSV.SelectedItems.Count > 0)
            {
                ListViewItem item = lvSV.SelectedItems[0];

                txtLast.Text = item.SubItems[0].Text;
                txtFirst.Text = item.SubItems[1].Text;
                txtPhone.Text = item.SubItems[2].Text;
            }
        }
    }
}
