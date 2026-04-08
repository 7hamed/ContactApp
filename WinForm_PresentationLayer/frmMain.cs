using BusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinForm_PresentationLayer
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void _RefreshDataGridView()
        {
            dgvContacts.DataSource = clsContact.GetAllContacts();
        }


        private void frmMain_Load(object sender, EventArgs e)
        {
            _RefreshDataGridView();
        }

        private void btnAddEditContact_Click(object sender, EventArgs e)
        {
            frmAddEditContact frm = new frmAddEditContact(-1);
            frm.ShowDialog();

            _RefreshDataGridView();
        }

        private void tsmEdit_Click(object sender, EventArgs e)
        {
            frmAddEditContact frm = new frmAddEditContact((int)dgvContacts.CurrentRow.Cells[0].Value);
            frm.ShowDialog();

            _RefreshDataGridView();
        }

        private void tsmDelete_Click(object sender, EventArgs e)
        {
            clsContact.DeleteContactByID((int)dgvContacts.CurrentRow.Cells[0].Value);

            _RefreshDataGridView();
        }

    }
}
