using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using CatalogNoteUniversitar.Models;
using CatalogNoteUniversitar.Services;

namespace CatalogNoteUniversitar
{
    public partial class DisciplineForm : Form
    {
        private readonly CatalogService _catalogService;

        public DisciplineForm(CatalogService catalogService)
        {
            InitializeComponent();
            _catalogService = catalogService;
            SetupDataGridView();
            PopulateTipEvaluareComboBox(); 
            LoadDiscipline(); 
        }

        private void SetupDataGridView()
        {
            dataGridViewDiscipline.AutoGenerateColumns = false;
            dataGridViewDiscipline.Columns.Clear();

            dataGridViewDiscipline.Columns.Add(new DataGridViewTextBoxColumn() { Name = "Id", DataPropertyName = "Id", Visible = false });
            dataGridViewDiscipline.Columns.Add(new DataGridViewTextBoxColumn() { Name = "Nume", DataPropertyName = "Nume", HeaderText = "Nume Disciplină" });
            dataGridViewDiscipline.Columns.Add(new DataGridViewTextBoxColumn() { Name = "Acronim", DataPropertyName = "Acronim", HeaderText = "Acronim" });
            dataGridViewDiscipline.Columns.Add(new DataGridViewTextBoxColumn() { Name = "TipEvaluare", DataPropertyName = "TipEvaluare", HeaderText = "Tip Evaluare" });

            dataGridViewDiscipline.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewDiscipline.ReadOnly = true;
        }

        private void PopulateTipEvaluareComboBox()
        {
            cmbTipEvaluare.Items.Add("Examen");
            cmbTipEvaluare.Items.Add("Colocviu");
            cmbTipEvaluare.SelectedIndex = 0;
        }

        private void LoadDiscipline()
        {
            try
            {
                List<Disciplina> discipline = _catalogService.GetAllDiscipline();
                dataGridViewDiscipline.DataSource = discipline;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Eroare la încărcarea disciplinelor: {ex.Message}", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddDisciplina_Click(object sender, EventArgs e)
        {
            try
            {
                Disciplina newDisciplina = new Disciplina
                {
                    Nume = txtNumeDisciplina.Text.Trim(),
                    Acronim = txtAcronim.Text.Trim(),
                    TipEvaluare = cmbTipEvaluare.SelectedItem?.ToString() 
                };
                _catalogService.AddDisciplina(newDisciplina);
                MessageBox.Show("Disciplina adăugată cu succes!", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputFields();
                LoadDiscipline();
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

        private void btnUpdateDisciplina_Click(object sender, EventArgs e)
        {
            if (dataGridViewDiscipline.CurrentRow == null || dataGridViewDiscipline.CurrentRow.DataBoundItem == null)
            {
                MessageBox.Show("Selectați o disciplină pentru a o actualiza.", "Avertisment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Disciplina selectedDisciplina = (Disciplina)dataGridViewDiscipline.CurrentRow.DataBoundItem;
                selectedDisciplina.Nume = txtNumeDisciplina.Text.Trim();
                selectedDisciplina.Acronim = txtAcronim.Text.Trim();
                selectedDisciplina.TipEvaluare = cmbTipEvaluare.SelectedItem?.ToString();

                _catalogService.UpdateDisciplina(selectedDisciplina);
                MessageBox.Show("Disciplina actualizată cu succes!", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputFields();
                LoadDiscipline();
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

        private void btnDeleteDisciplina_Click(object sender, EventArgs e)
        {
            if (dataGridViewDiscipline.CurrentRow == null || dataGridViewDiscipline.CurrentRow.DataBoundItem == null)
            {
                MessageBox.Show("Selectați o disciplină pentru a o șterge.", "Avertisment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show("Sunteți sigur că doriți să ștergeți această disciplină? Vor fi șterse și toate notele asociate!", "Confirmare Ștergere", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    Disciplina selectedDisciplina = (Disciplina)dataGridViewDiscipline.CurrentRow.DataBoundItem;
                    _catalogService.DeleteDisciplina(selectedDisciplina.Id);
                    MessageBox.Show("Disciplina ștearsă cu succes!", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearInputFields();
                    LoadDiscipline();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"A apărut o eroare la ștergere: {ex.Message}", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dataGridViewDiscipline_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dataGridViewDiscipline.Rows.Count)
            {
                Disciplina selectedDisciplina = (Disciplina)dataGridViewDiscipline.Rows[e.RowIndex].DataBoundItem;
                if (selectedDisciplina != null)
                {
                    txtNumeDisciplina.Text = selectedDisciplina.Nume;
                    txtAcronim.Text = selectedDisciplina.Acronim;
                    cmbTipEvaluare.SelectedItem = selectedDisciplina.TipEvaluare; 
                }
            }
        }

        private void ClearInputFields()
        {
            txtNumeDisciplina.Clear();
            txtAcronim.Clear();
            cmbTipEvaluare.SelectedIndex = 0; 
            txtNumeDisciplina.Focus();
        }
    }
}