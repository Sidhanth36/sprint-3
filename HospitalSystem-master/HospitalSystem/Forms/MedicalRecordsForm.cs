using System;
using System.Drawing;
using System.Windows.Forms;
using HospitalSystem.Data;
using HospitalSystem.Models;
using System.Collections.Generic;

namespace HospitalSystem.Forms
{
  
    public class MedicalRecordsForm : Form
    {
        private Patient _currentPatient;
        private ListView listRecords;
        private Panel panelDetail;
        private Label lblDiagnosis, lblTreatment, lblPrescription, lblNotes, lblDoctor, lblDate;

        public MedicalRecordsForm(Patient patient)
        {
            _currentPatient = patient;
            InitializeComponents();
            LoadRecords();
        }

        private void InitializeComponents()
        {
            this.Text = "My Medical Records";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

        
            Panel panelHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = Color.FromArgb(0, 140, 80)
            };
            Label lblTitle = new Label
            {
                Text = "📋  My Medical Records",
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            panelHeader.Controls.Add(lblTitle);

            
            Label lblListTitle = new Label
            {
                Text = "Your Records — click a row to see details",
                Font = new Font("Segoe UI", 9, FontStyle.Italic),
                ForeColor = Color.Gray,
                Left = 15,
                Top = 80,
                AutoSize = true
            };

            listRecords = new ListView
            {
                Left = 15,
                Top = 100,
                Width = 750,
                Height = 180,
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                Font = new Font("Segoe UI", 9),
                BorderStyle = BorderStyle.FixedSingle
            };
            listRecords.Columns.Add("Date", 110);
            listRecords.Columns.Add("Doctor", 170);
            listRecords.Columns.Add("Diagnosis", 280);
            listRecords.Columns.Add("Status", 160);
            listRecords.SelectedIndexChanged += ListRecords_SelectedIndexChanged;

            
            panelDetail = new Panel
            {
                Left = 15,
                Top = 295,
                Width = 750,
                Height = 250,
                BackColor = Color.FromArgb(245, 255, 250),
                BorderStyle = BorderStyle.FixedSingle,
                Visible = false
            };

            Label lblDetailTitle = new Label
            {
                Text = "Record Details",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 100, 60),
                Left = 15,
                Top = 10,
                AutoSize = true
            };

            lblDoctor = MakeDetailLabel("", 15, 38, 350);
            lblDate = MakeDetailLabel("", 380, 38, 350);
            MakeDetailSectionLabel("Diagnosis:", 15, 65);
            lblDiagnosis = MakeDetailLabel("", 15, 85, 720);
            MakeDetailSectionLabel("Treatment:", 15, 110);
            lblTreatment = MakeDetailLabel("", 15, 130, 720);
            MakeDetailSectionLabel("Prescription:", 15, 155);
            lblPrescription = MakeDetailLabel("", 15, 175, 720);
            MakeDetailSectionLabel("Notes:", 15, 200);
            lblNotes = MakeDetailLabel("", 15, 220, 720);

            panelDetail.Controls.Add(lblDetailTitle);
            panelDetail.Controls.Add(lblDoctor);
            panelDetail.Controls.Add(lblDate);
            panelDetail.Controls.Add(lblDiagnosis);
            panelDetail.Controls.Add(lblTreatment);
            panelDetail.Controls.Add(lblPrescription);
            panelDetail.Controls.Add(lblNotes);

            Button btnClose = new Button
            {
                Text = "← Back to Dashboard",
                Left = 15,
                Top = 555,
                Width = 180,
                Height = 35,
                Font = new Font("Segoe UI", 10),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(0, 102, 178),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnClose.Click += (s, e) => this.Close();

            this.Controls.Add(panelHeader);
            this.Controls.Add(lblListTitle);
            this.Controls.Add(listRecords);
            this.Controls.Add(panelDetail);
            this.Controls.Add(btnClose);
        }

        private Label MakeDetailLabel(string text, int left, int top, int width)
        {
            Label lbl = new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(40, 40, 40),
                Left = left,
                Top = top,
                Width = width,
                AutoSize = false,
                BackColor = Color.Transparent
            };
            return lbl;
        }

        private void MakeDetailSectionLabel(string text, int left, int top)
        {
            Label lbl = new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 100, 60),
                Left = left,
                Top = top,
                AutoSize = true,
                BackColor = Color.Transparent
            };
            panelDetail.Controls.Add(lbl);
        }

        private void LoadRecords()
        {
            listRecords.Items.Clear();
            List<MedicalRecord> records = DataStore.GetRecordsForPatient(_currentPatient.PatientId);

            if (records.Count == 0)
            {
                ListViewItem noRecords = new ListViewItem("No records found");
                noRecords.SubItems.Add("—");
                noRecords.SubItems.Add("—");
                noRecords.SubItems.Add("—");
                listRecords.Items.Add(noRecords);
                return;
            }

            foreach (var record in records)
            {
                ListViewItem item = new ListViewItem(record.RecordDate.ToString("dd/MM/yyyy"));
                item.SubItems.Add(record.DoctorName);
                item.SubItems.Add(record.Diagnosis);
                item.SubItems.Add("On File");
                item.Tag = record;
                listRecords.Items.Add(item);
            }
        }

        private void ListRecords_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listRecords.SelectedItems.Count > 0 && listRecords.SelectedItems[0].Tag is MedicalRecord record)
            {
                lblDoctor.Text = $"Doctor: {record.DoctorName}";
                lblDate.Text = $"Date: {record.RecordDate:dd MMMM yyyy}";
                lblDiagnosis.Text = record.Diagnosis;
                lblTreatment.Text = record.Treatment;
                lblPrescription.Text = record.Prescription;
                lblNotes.Text = record.Notes;
                panelDetail.Visible = true;
            }
        }
    }
}
