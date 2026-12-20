using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using CatalogNoteUniversitar.Models; 
using CatalogNoteUniversitar.Services;

namespace CatalogNoteUniversitar
{
    public partial class StudentsForm : Form
    {
        private readonly CatalogService _catalogService;

        public StudentsForm(CatalogService catalogService)
        {
            InitializeComponent();
            _catalogService = catalogService;
            SetupDataGridView();
            LoadStudents();
        }


        private void SetupDataGridView()
        {
            dataGridViewStudents.AutoGenerateColumns = false;
            dataGridViewStudents.Columns.Clear();

            dataGridViewStudents.Columns.Add(new DataGridViewTextBoxColumn() { Name = "Id", DataPropertyName = "Id", Visible = false });
            dataGridViewStudents.Columns.Add(new DataGridViewTextBoxColumn() { Name = "Nume", DataPropertyName = "Nume", HeaderText = "Nume" });
            dataGridViewStudents.Columns.Add(new DataGridViewTextBoxColumn() { Name = "Prenume", DataPropertyName = "Prenume", HeaderText = "Prenume" });
            dataGridViewStudents.Columns.Add(new DataGridViewTextBoxColumn() { Name = "Email", DataPropertyName = "Email", HeaderText = "Email" });
            dataGridViewStudents.Columns.Add(new DataGridViewTextBoxColumn() { Name = "Grupa", DataPropertyName = "Grupa", HeaderText = "Grupa" });

            dataGridViewStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewStudents.ReadOnly = true;
        }

        private void LoadStudents()
        {
            try
            {
                List<Student> students = _catalogService.GetAllStudents();
                dataGridViewStudents.DataSource = students;
            }
            catch (Exception ex)
            {

                MessageBox.Show($"Eroare la încărcarea studenților: {ex.Message}", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddStudent_Click(object sender, EventArgs e)
        {
            try
            {

                Student newStudent = new Student
                {
                    Nume = txtNume.Text.Trim(),
                    Prenume = txtPrenume.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    Grupa = txtGrupa.Text.Trim()
                };

                _catalogService.AddStudent(newStudent);
                MessageBox.Show("Student adăugat cu succes!", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputFields();
                LoadStudents();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Eroare de Validare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"A apărut o eroare: {ex.Message}", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdateStudent_Click(object sender, EventArgs e)
        {

            if (dataGridViewStudents.CurrentRow == null || dataGridViewStudents.CurrentRow.DataBoundItem == null)
            {
                MessageBox.Show("Selectați un student pentru a-l actualiza.", "Avertisment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {

                Student selectedStudent = (Student)dataGridViewStudents.CurrentRow.DataBoundItem;

                selectedStudent.Nume = txtNume.Text.Trim();
                selectedStudent.Prenume = txtPrenume.Text.Trim();
                selectedStudent.Email = txtEmail.Text.Trim();
                selectedStudent.Grupa = txtGrupa.Text.Trim();

                _catalogService.UpdateStudent(selectedStudent);
                MessageBox.Show("Student actualizat cu succes!", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputFields();
                LoadStudents();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Eroare de Validare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"A apărut o eroare: {ex.Message}", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteStudent_Click(object sender, EventArgs e)
        {
            if (dataGridViewStudents.CurrentRow == null || dataGridViewStudents.CurrentRow.DataBoundItem == null)
            {
                MessageBox.Show("Selectați un student pentru a-l șterge.", "Avertisment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            DialogResult confirm = MessageBox.Show("Sunteți sigur că doriți să ștergeți acest student? Vor fi șterse și toate notele asociate!", "Confirmare Ștergere", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    Student selectedStudent = (Student)dataGridViewStudents.CurrentRow.DataBoundItem;
                    _catalogService.DeleteStudent(selectedStudent.Id);
                    MessageBox.Show("Student șters cu succes!", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearInputFields();
                    LoadStudents();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"A apărut o eroare la ștergere: {ex.Message}", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        private void dataGridViewStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex >= 0 && e.RowIndex < dataGridViewStudents.Rows.Count)
            {

                Student selectedStudent = (Student)dataGridViewStudents.Rows[e.RowIndex].DataBoundItem;
                if (selectedStudent != null)
                {

                    txtNume.Text = selectedStudent.Nume;
                    txtPrenume.Text = selectedStudent.Prenume;
                    txtEmail.Text = selectedStudent.Email;
                    txtGrupa.Text = selectedStudent.Grupa;
                }
            }
        }


        private void ClearInputFields()
        {
            txtNume.Clear();
            txtPrenume.Clear();
            txtEmail.Clear();
            txtGrupa.Clear();
            txtNume.Focus();
        }
    }
}    