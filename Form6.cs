using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic.Devices;
using OOP6.DB;
using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace OOP6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public AddDbContext DBcontext;
        public BindingList<Patient> patient;

        private void patientListChanged(object? sender, ListChangedEventArgs e)
        {
            listView1.Items.Clear();
            foreach (var patient in DBcontext.Patients.Local.ToList())
            {
                ListViewItem item = new ListViewItem();
                item.SubItems.Clear();

                item.SubItems[0].Text = "" + patient.PatientId;
                item.SubItems.Add(patient.PatientName);
                item.SubItems.Add(patient.Surname);
                item.SubItems.Add(patient.Year.ToString());
                item.SubItems.Add(patient.Diagnosis);
                item.SubItems.Add(patient.Treatment);

                listView1.Items.Add(item);
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            DBcontext = new AddDbContext();
            DBcontext.Database.EnsureDeleted();
            DBcontext.Database.EnsureCreated();

            patient = DBcontext.Patients.Local.ToBindingList();
            patient.ListChanged += patientListChanged;

            listBox1.DataSource = patient;
            listBox1.ValueMember = "PatientId";
            listBox1.DisplayMember = "Fullname";

            DBcontext.Patients.Load();

            patientBindingSource.DataSource = patient;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text) ||
      string.IsNullOrEmpty(textBox2.Text) ||
      string.IsNullOrEmpty(textBox3.Text) || string.IsNullOrEmpty(textBox4.Text) || string.IsNullOrEmpty(textBox5.Text))
            {
                MessageBox.Show("Заповніть всі поля.");
                return;
            }

            if (!int.TryParse(textBox3.Text, out int year))
            {
                MessageBox.Show("Рік народження має бути числом!");
                return;
            }

            patient.Add(new Patient
            {
                PatientName = textBox1.Text,
                Surname = textBox2.Text,
                Year = int.Parse(textBox3.Text),
                Diagnosis = textBox1.Text,
                Treatment = textBox1.Text,
            });
            DBcontext.SaveChanges();
            patient.ResetBindings();
        }

        async private void button2_Click(object sender, EventArgs e)
        {
            var entity = DBcontext.Find<Patient>(listBox1.SelectedValue);
            if (entity != null)
            {
                if (string.IsNullOrEmpty(textBox1.Text) ||
                    string.IsNullOrEmpty(textBox2.Text) ||
                    string.IsNullOrEmpty(textBox3.Text) ||
                    string.IsNullOrEmpty(textBox4.Text) ||
                    string.IsNullOrEmpty(textBox5.Text))
                {
                    MessageBox.Show("Заповніть всі поля!");
                    return;
                }

                if (!int.TryParse(textBox3.Text, out int year))
                {
                    MessageBox.Show("Рік має бути числом!");
                    return;
                }

                entity.PatientName = textBox1.Text;
                entity.Surname = textBox2.Text;
                entity.Year = year;
                entity.Diagnosis = textBox4.Text;
                entity.Treatment = textBox5.Text;
                await DBcontext.SaveChangesAsync();
                patient.ResetBindings();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            var entity = DBcontext.Find<Patient>(listBox1.SelectedValue);
            if (entity != null)
            {
                patient.Remove(entity);
                DBcontext.SaveChanges();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                DBcontext.SaveChanges();
                patient.ResetBindings();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка: " + ex.Message);
            }
        }
    }
}
