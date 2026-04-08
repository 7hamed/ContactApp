using BusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinForm_PresentationLayer
{
    public partial class frmAddEditContact : Form
    {
        private enum enMode { AddNew = 1, Update = 2}
        
        private enMode _Mode;
        private int _ContactID;
        private clsContact _Contact;


        public frmAddEditContact(int contactID)
        {
            InitializeComponent();

            this._ContactID = contactID;

            if (_ContactID != -1)
            {
                _Mode = enMode.Update;
            }
            else
            {
                _Mode = enMode.AddNew;
            }
        }

        private void _RefreshComboBoxCountry()
        {
            cbCountry.Items.Clear();

            foreach (DataRow row in clsCountry.GetAllCountries().Rows)
            {
                cbCountry.Items.Add(row["CountryName"]);
            }

        }

        private void _AddNewContactMode()
        {
            this.Text = "Add New Contact";
            lblTitle.Text = "Add New Contact";

            txtID.Text = "- - -";
            txtID.Enabled = false;

            txtFirstName.Text = "";
            txtLastName.Text = "";
            dtpDateOfBirth.Value = DateTime.Now;
            txtPhone.Text = "";
            txtEmail.Text = "";
            rtxtAddress.Text = "";
            cbCountry.SelectedIndex = -1; // important
            pbImage.Image = null;
        }

        private void _UpdateContactMode()
        {
            this.Text = "Update Contact";
            lblTitle.Text = "Update Contact";

            txtID.Text = _Contact.ID.ToString();
            txtID.Enabled = false;

            txtFirstName.Text = _Contact.FirstName;
            txtLastName.Text = _Contact.LastName;
            dtpDateOfBirth.Value = _Contact.DateOfBirth;
            txtPhone.Text = _Contact.Phone;
            txtEmail.Text = _Contact.Email;
            rtxtAddress.Text = _Contact.Address;
            
            cbCountry.SelectedIndex = cbCountry.FindString(clsCountry.Find(_Contact.CountryID).Name);// important
            
            if (_Contact.ImagePath != "" && File.Exists(_Contact.ImagePath))
                pbImage.Load(_Contact.ImagePath);
            else
                pbImage.Image = null;

        }

        private void _LoadDataForm()
        {
            _RefreshComboBoxCountry();

            switch (_Mode)
            {
                case enMode.AddNew:
                    _Contact = new clsContact(); // new contact AddNew mode
                    _AddNewContactMode();

                    break;

                case enMode.Update:
                    _Contact = clsContact.Find(_ContactID);
                    if (_Contact == null)
                    {
                        MessageBox.Show($"Contact with [{_ContactID}] not exist, close the form...");
                        this.Close();
                    }

                    _UpdateContactMode();

                    break;
            }
        }

        private void frmAddEditContact_Load(object sender, EventArgs e)
        {
            _LoadDataForm();
        }

        private bool _isSectionsValid()
        {
            return !(string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtLastName.Text) ||
                string.IsNullOrWhiteSpace(txtPhone.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(rtxtAddress.Text) ||
                cbCountry.SelectedIndex == -1);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!_isSectionsValid())
            {
                MessageBox.Show("please do the required sections...");
                return;
            }
            
            _Contact.FirstName = txtFirstName.Text;
            _Contact.LastName = txtLastName.Text;
            _Contact.DateOfBirth = dtpDateOfBirth.Value;
            _Contact.Phone = txtPhone.Text;
            _Contact.Email = txtEmail.Text;
            _Contact.Address = rtxtAddress.Text;
            
            _Contact.CountryID = clsCountry.Find(cbCountry.SelectedItem.ToString()).ID;
            
            if (pbImage.Image != null)
                _Contact.ImagePath = pbImage.ImageLocation;
            else
                _Contact.ImagePath = "";


            if (_Contact.Save())
            {
                MessageBox.Show("Contact Save Successfully.");
                _Mode = enMode.Update;
            }
            else
            {
                MessageBox.Show("Contact Not Save :( ");
                return;
            }

            _ContactID = _Contact.ID;
            _LoadDataForm();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnUploadImage_Click(object sender, EventArgs e)
        {
            DialogResult result = ofdImage.ShowDialog();
            
            if (result == DialogResult.OK)
            {
                pbImage.Load(ofdImage.FileName);
                btnUploadImage.Visible = false;
            }
        }

        private void btnDeleteImage_Click(object sender, EventArgs e)
        {
            pbImage.Image = null;
            btnUploadImage.Visible = true;

        }

        private void txt_Validating(object sender, CancelEventArgs e)
        {
            TextBox control = ((TextBox)sender);

            if (string.IsNullOrWhiteSpace(control.Text))
            {
                ErrorProvider.SetError(control, "Required");
            }
            else
            {
                ErrorProvider.SetError(control, "");
            }
        }

        private void cbCountry_Validating(object sender, CancelEventArgs e)
        {
            if (cbCountry.SelectedIndex == -1)
            {
                ErrorProvider.SetError(cbCountry, "Select a country");
            }
            else
            {
                ErrorProvider.SetError(cbCountry, "");
            }
        }

        private void rtxtAddress_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(rtxtAddress.Text))
            {
                ErrorProvider.SetError(rtxtAddress, "Required");
            }
            else
            {
                ErrorProvider.SetError(rtxtAddress, "");
            }
        }



    }
}
