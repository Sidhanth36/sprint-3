using System;
using System.Drawing;
using System.Windows.Forms;
using HospitalSystem.Models;

namespace HospitalSystem.Forms
{
    public class ProfileForm : Form
    {
        private Patient _currentPatient;
        private TextBox txtFullName, txtEmail, txtDOB, txtPhone, txtAddress;
        private Label lblMessage;

        public ProfileForm(Patient patient)
        {
            _currentPatient = patient;
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            this.Text = "My Profile";
            this.Size = new Size(480, 560);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            Panel panelHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = Color.FromArgb(100, 0, 160)
            };
            Label lblTitle = new Label
            {
                Text = "👤  My Profile",
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            panelHeader.Controls.Add(lblTitle);

            int y = 90;
            int gap = 55;

            AddLabel("Full Name", 40, y);
            txtFullName = AddField(40, y + 22, 380, _currentPatient.FullName);

            AddLabel("Email Address", 40, y + gap);
            txtEmail = AddField(40, y + gap + 22, 380, _currentPatient.Email);
            txtEmail.ReadOnly = true;
            txtEmail.BackColor = Color.FromArgb(240, 240, 240);

            AddLabel("Date of Birth", 40, y + gap * 2);
            txtDOB = AddField(40, y + gap * 2 + 22, 380, _currentPatient.DateOfBirth);

            AddLabel("Phone Number", 40, y + gap * 3);
            txtPhone = AddField(40, y + gap * 3 + 22, 380, _currentPatient.PhoneNumber);

            AddLabel("Address", 40, y + gap * 4);
            txtAddress = AddField(40, y + gap * 4 + 22, 380, _currentPatient.Address);

            lblMessage = new Label
            {
                Left = 40,
                Top = y + gap * 5 + 10,
                Width = 380,
                Height = 25,
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Green,
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = false
            };

            Button btnSave = new Button
            {
                Text = "Save Changes",
                Left = 40,
                Top = y + gap * 5 + 38,
                Width = 180,
                Height = 40,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(100, 0, 160),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;

            Button btnBack = new Button
            {
                Text = "← Back",
                Left = 240,
                Top = y + gap * 5 + 38,
                Width = 180,
                Height = 40,
                Font = new Font("Segoe UI", 10),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(100, 0, 160),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnBack.Click += (s, e) => this.Close();

            this.Controls.Add(panelHeader);
            this.Controls.Add(lblMessage);
            this.Controls.Add(btnSave);
            this.Controls.Add(btnBack);
        }

        private void AddLabel(string text, int left, int top)
        {
            Label lbl = new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(60, 60, 60),
                Left = left,
                Top = top,
                AutoSize = true
            };
            this.Controls.Add(lbl);
        }

        private TextBox AddField(int left, int top, int width, string value)
        {
            TextBox txt = new TextBox
            {
                Left = left,
                Top = top,
                Width = width,
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle,
                Text = value
            };
            this.Controls.Add(txt);
            return txt;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            _currentPatient.FullName = txtFullName.Text.Trim();
            _currentPatient.DateOfBirth = txtDOB.Text.Trim();
            _currentPatient.PhoneNumber = txtPhone.Text.Trim();
            _currentPatient.Address = txtAddress.Text.Trim();

            lblMessage.ForeColor = Color.Green;
            lblMessage.Text = "✔ Profile updated successfully!";
        }
    }
}
