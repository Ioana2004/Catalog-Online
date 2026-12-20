using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using CatalogNoteUniversitar.Models;
using CatalogNoteUniversitar.Services;

namespace CatalogNoteUniversitar
{
    public partial class GradesForm : Form
    {
        private readonly CatalogService _catalogService;

        public GradesForm(CatalogService catalogService)
        {
            InitializeComponent();
            _catalogService = catalogService;
            SetupDataGridView();
            PopulateComboBoxes();
            LoadGrades();

            numNota.Minimum = 1;
            numNota.Maximum = 10;
        }

        private void SetupDataGridView()
        {
            dataGridViewGrades.AutoGenerateColumns = false;
            dataGridViewGrades.Columns.Clear();
            dataGridViewGrades.Columns.Add(new DataGridViewTextBoxColumn() { Name = "Id", DataPropertyName = "Id", Visible = false });
            dataGridViewGrades.Columns.Add(new DataGridViewTextBoxColumn() { Name = "StudentId", DataPropertyName = "StudentId", Visible = false });
            dataGridViewGrades.Columns.Add(new DataGridViewTextBoxColumn() { Name = "DisciplinaId", DataPropertyName = "DisciplinaId", Visible = false });

            dataGridViewGrades.Columns.Add(new DataGridViewTextBoxColumn() { Name = "StudentNume", DataPropertyName = "StudentNume", HeaderText = "Student" });
            dataGridViewGrades.Columns.Add(new DataGridViewTextBoxColumn() { Name = "DisciplinaNume", DataPropertyName = "DisciplinaNume", HeaderText = "Disciplină" });

            dataGridViewGrades.Columns.Add(new DataGridViewTextBoxColumn() { Name = "ValoareNota", DataPropertyName = "ValoareNota", HeaderText = "Nota" });
            dataGridViewGrades.Columns.Add(new DataGridViewTextBoxColumn() { Name = "DataNotarii", DataPropertyName = "DataNotarii", HeaderText = "Data Notării" });

            dataGridViewGrades.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewGrades.ReadOnly = true;
        }

        private void PopulateComboBoxes()
        {

            var students = _catalogService.GetAllStudents();
            cmbStudents.DataSource = students;

            cmbStudents.DisplayMember = "NumeComplet";
            cmbStudents.ValueMember = "Id";
            cmbStudents.SelectedIndex = -1;

            var discipline = _catalogService.GetAllDiscipline();
            cmbDiscipline.DataSource = discipline;
            cmbDiscipline.DisplayMember = "Nume";
            cmbDiscipline.ValueMember = "Id";
            cmbDiscipline.SelectedIndex = -1;
        }

        private void LoadGrades()
        {
            try
            {
                var notes = _catalogService.GetAllNotes();

                var notesDisplayList = notes.Select(n => new
                {
                    n.Id,
                    n.StudentId,
                    n.DisciplinaId,
                    StudentNume = n.Student != null ? $"{n.Student.Nume} {n.Student.Prenume}" : "N/A",
                    DisciplinaNume = n.Disciplina != null ? n.Disciplina.Nume : "N/A",
                    n.ValoareNota,
                    n.DataNotarii
                }).ToList();

                dataGridViewGrades.DataSource = notesDisplayList;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Eroare la încărcarea notelor: {ex.Message}", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddNota_Click(object sender, EventArgs e)
        {
            try
            {

                if (cmbStudents.SelectedValue == null || cmbDiscipline.SelectedValue == null)
                {
                    MessageBox.Show("Selectați un student și o disciplină.", "Avertisment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Nota newNota = new Nota
                {
                    StudentId = (Guid)cmbStudents.SelectedValue,
                    DisciplinaId = (Guid)cmbDiscipline.SelectedValue,
                    ValoareNota = (int)numNota.Value,
                    DataNotarii = dtpDataNotarii.Value
                };

                _catalogService.AddNota(newNota);
                MessageBox.Show("Nota adăugată cu succes!", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputFields();
                LoadGrades();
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

        private void btnUpdateNota_Click(object sender, EventArgs e)
        {
            if (dataGridViewGrades.CurrentRow == null || dataGridViewGrades.CurrentRow.DataBoundItem == null)
            {
                MessageBox.Show("Selectați o notă pentru a o actualiza.", "Avertisment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {

                var selectedGradeDisplay = dataGridViewGrades.CurrentRow.DataBoundItem;

                Guid selectedNotaId = (Guid)selectedGradeDisplay.GetType().GetProperty("Id").GetValue(selectedGradeDisplay, null);

                Nota notaToUpdate = _catalogService.GetNotaById(selectedNotaId);

                if (notaToUpdate != null)
                {
                    if (cmbStudents.SelectedValue == null || cmbDiscipline.SelectedValue == null)
                    {
                        MessageBox.Show("Selectați un student și o disciplină.", "Avertisment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    notaToUpdate.StudentId = (Guid)cmbStudents.SelectedValue;
                    notaToUpdate.DisciplinaId = (Guid)cmbDiscipline.SelectedValue;
                    notaToUpdate.ValoareNota = (int)numNota.Value;
                    notaToUpdate.DataNotarii = dtpDataNotarii.Value;

                    _catalogService.UpdateNota(notaToUpdate);
                    MessageBox.Show("Nota actualizată cu succes!", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearInputFields();
                    LoadGrades();
                }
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

        private void btnDeleteNota_Click(object sender, EventArgs e)
        {
            if (dataGridViewGrades.CurrentRow == null || dataGridViewGrades.CurrentRow.DataBoundItem == null)
            {
                MessageBox.Show("Selectați o notă pentru a o șterge.", "Avertisment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show("Sunteți sigur că doriți să ștergeți această notă?", "Confirmare Ștergere", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    var selectedGradeDisplay = dataGridViewGrades.CurrentRow.DataBoundItem;
                    Guid selectedNotaId = (Guid)selectedGradeDisplay.GetType().GetProperty("Id").GetValue(selectedGradeDisplay, null);

                    _catalogService.DeleteNota(selectedNotaId);
                    MessageBox.Show("Nota ștearsă cu succes!", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearInputFields();
                    LoadGrades();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"A apărut o eroare la ștergere: {ex.Message}", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dataGridViewGrades_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dataGridViewGrades.Rows.Count)
            {

                var selectedGradeDisplay = dataGridViewGrades.Rows[e.RowIndex].DataBoundItem;
                Guid notaId = (Guid)selectedGradeDisplay.GetType().GetProperty("Id").GetValue(selectedGradeDisplay, null);
                Nota selectedNota = _catalogService.GetNotaById(notaId);

                if (selectedNota != null)
                {

                    cmbStudents.SelectedValue = selectedNota.StudentId;
                    cmbDiscipline.SelectedValue = selectedNota.DisciplinaId;
                    numNota.Value = selectedNota.ValoareNota;
                    dtpDataNotarii.Value = selectedNota.DataNotarii;
                }
            }
        }

        private void ClearInputFields()
        {
            cmbStudents.SelectedIndex = -1;
            cmbDiscipline.SelectedIndex = -1;
            numNota.Value = 1;
            dtpDataNotarii.Value = DateTime.Now;

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void cmbStudents_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbStudents.DisplayMember = "NumeComplet";      // ce se afișează
            cmbStudents.ValueMember = "Id";                 // ce se folosește intern (GUID)
        }

      
    }
}