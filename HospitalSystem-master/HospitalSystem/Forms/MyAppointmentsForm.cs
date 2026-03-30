using System;
using System.Drawing;
using System.Windows.Forms;
using HospitalSystem.Data;
using HospitalSystem.Models;
using System.Collections.Generic;

namespace HospitalSystem.Forms
{
  
    public class MyAppointmentsForm : Form
    {
        private Patient _currentPatient;
        private ListView listAppointments;

        public MyAppointmentsForm(Patient patient)
        {
            _currentPatient = patient;
            InitializeComponents();
            LoadAppointments();
        }

        private void InitializeComponents()
        {
            this.Text = "My Appointments";
            this.Size = new Size(760, 520);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            Panel panelHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = Color.FromArgb(180, 100, 0)
            };
            Label lblTitle = new Label
            {
                Text = "🗓  My Appointments",
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            panelHeader.Controls.Add(lblTitle);

            Label lblHint = new Label
            {
                Text = "Select an appointment and click 'Cancel Appointment' to remove it.",
                Font = new Font("Segoe UI", 9, FontStyle.Italic),
                ForeColor = Color.Gray,
                Left = 20,
                Top = 82,
                AutoSize = true
            };

            listAppointments = new ListView
            {
                Left = 20,
                Top = 105,
                Width = 700,
                Height = 310,
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                Font = new Font("Segoe UI", 9),
                BorderStyle = BorderStyle.FixedSingle
            };
            listAppointments.Columns.Add("Date", 110);
            listAppointments.Columns.Add("Time", 70);
            listAppointments.Columns.Add("Doctor", 170);
            listAppointments.Columns.Add("Reason", 220);
            listAppointments.Columns.Add("Status", 110);

            Button btnCancel = new Button
            {
                Text = "Cancel Appointment",
                Left = 20,
                Top = 430,
                Width = 200,
                Height = 40,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(200, 50, 50),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += BtnCancel_Click;

            Button btnBook = new Button
            {
                Text = "Book New Appointment",
                Left = 240,
                Top = 430,
                Width = 200,
                Height = 40,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(0, 102, 178),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnBook.FlatAppearance.BorderSize = 0;
            btnBook.Click += (s, e) =>
            {
                new BookAppointmentForm(_currentPatient).ShowDialog();
                LoadAppointments();
            };

            Button btnBack = new Button
            {
                Text = "← Back",
                Left = 460,
                Top = 430,
                Width = 120,
                Height = 40,
                Font = new Font("Segoe UI", 10),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(0, 102, 178),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnBack.Click += (s, e) => this.Close();

            this.Controls.Add(panelHeader);
            this.Controls.Add(lblHint);
            this.Controls.Add(listAppointments);
            this.Controls.Add(btnCancel);
            this.Controls.Add(btnBook);
            this.Controls.Add(btnBack);
        }

        private void LoadAppointments()
        {
            listAppointments.Items.Clear();
            List<Appointment> appointments = DataStore.GetAppointmentsForPatient(_currentPatient.PatientId);

            if (appointments.Count == 0)
            {
                ListViewItem empty = new ListViewItem("No appointments");
                empty.SubItems.Add("—");
                empty.SubItems.Add("—");
                empty.SubItems.Add("—");
                empty.SubItems.Add("—");
                listAppointments.Items.Add(empty);
                return;
            }

            foreach (var appt in appointments)
            {
                ListViewItem item = new ListViewItem(appt.AppointmentDate.ToString("dd/MM/yyyy"));
                item.SubItems.Add(appt.TimeSlot);
                item.SubItems.Add(appt.DoctorName);
                item.SubItems.Add(appt.Reason);
                item.SubItems.Add(appt.Status);
                item.Tag = appt;

                if (appt.Status == "Cancelled")
                    item.ForeColor = Color.Gray;
                else if (appt.AppointmentDate < DateTime.Today)
                    item.ForeColor = Color.DarkGray;
                else
                    item.ForeColor = Color.FromArgb(0, 100, 40);

                listAppointments.Items.Add(item);
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            if (listAppointments.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select an appointment to cancel.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (listAppointments.SelectedItems[0].Tag is Appointment appt)
            {
                if (appt.Status == "Cancelled")
                {
                    MessageBox.Show("This appointment is already cancelled.", "Already Cancelled",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                DialogResult result = MessageBox.Show(
                    $"Are you sure you want to cancel your appointment with {appt.DoctorName} on {appt.AppointmentDate:dd/MM/yyyy} at {appt.TimeSlot}?",
                    "Confirm Cancellation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    appt.Status = "Cancelled";
                    LoadAppointments();
                    MessageBox.Show("Your appointment has been cancelled.", "Cancelled",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}
