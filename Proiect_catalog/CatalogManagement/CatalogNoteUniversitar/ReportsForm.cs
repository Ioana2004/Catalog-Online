using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using CatalogNoteUniversitar.Models;
using CatalogNoteUniversitar.Services;

namespace CatalogNoteUniversitar
{
    public partial class ReportsForm : Form
    {
        private readonly CatalogService _catalogService;

        public ReportsForm(CatalogService catalogService)
        {
            InitializeComponent();
            _catalogService = catalogService;
            SetupDataGridView();

            GenerateAllStudentsWithGradesReport();
        }

        private void SetupDataGridView()
        {
            dataGridViewReports.AutoGenerateColumns = false;
            dataGridViewReports.ReadOnly = true;
            dataGridViewReports.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void btnGenerateReport_Click(object sender, EventArgs e)
        {
            if (rbAllStudentsWithGrades.Checked)
            {
                GenerateAllStudentsWithGradesReport();
            }
            else if (rbStudentGradesAverage.Checked)
            {

                GenerateStudentGradesAverageReport();
            }

        }

        private void GenerateAllStudentsWithGradesReport()
        {
            try
            {
                dataGridViewReports.Columns.Clear();

                dataGridViewReports.Columns.Add(new DataGridViewTextBoxColumn() { HeaderText = "Nume Student", DataPropertyName = "StudentNume" });
                dataGridViewReports.Columns.Add(new DataGridViewTextBoxColumn() { HeaderText = "Prenume Student", DataPropertyName = "StudentPrenume" });
                dataGridViewReports.Columns.Add(new DataGridViewTextBoxColumn() { HeaderText = "Grupa", DataPropertyName = "StudentGrupa" });
                dataGridViewReports.Columns.Add(new DataGridViewTextBoxColumn() { HeaderText = "Disciplină", DataPropertyName = "DisciplinaNume" });
                dataGridViewReports.Columns.Add(new DataGridViewTextBoxColumn() { HeaderText = "Nota", DataPropertyName = "ValoareNota" });
                dataGridViewReports.Columns.Add(new DataGridViewTextBoxColumn() { HeaderText = "Data Notării", DataPropertyName = "DataNotarii" });

                var allNotes = _catalogService.GetAllNotes();

                var reportData = allNotes.Select(n => new
                {
                    StudentNume = n.Student?.Nume ?? "N/A",
                    StudentPrenume = n.Student?.Prenume ?? "N/A",
                    StudentGrupa = n.Student?.Grupa ?? "N/A",
                    DisciplinaNume = n.Disciplina?.Nume ?? "N/A",
                    n.ValoareNota,
                    DataNotarii = n.DataNotarii.ToShortDateString()
                }).ToList();

                dataGridViewReports.DataSource = reportData;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Eroare la generarea raportului (Toți Studenții cu Note): {ex.Message}", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void GenerateStudentGradesAverageReport()
        {
            try
            {
                dataGridViewReports.Columns.Clear();

                dataGridViewReports.Columns.Add(new DataGridViewTextBoxColumn() { HeaderText = "Nume Student", DataPropertyName = "StudentNume" });
                dataGridViewReports.Columns.Add(new DataGridViewTextBoxColumn() { HeaderText = "Prenume Student", DataPropertyName = "StudentPrenume" });
                dataGridViewReports.Columns.Add(new DataGridViewTextBoxColumn() { HeaderText = "Grupa", DataPropertyName = "StudentGrupa" });
                dataGridViewReports.Columns.Add(new DataGridViewTextBoxColumn() { HeaderText = "Disciplină", DataPropertyName = "DisciplinaNume" });
                dataGridViewReports.Columns.Add(new DataGridViewTextBoxColumn() { HeaderText = "Media", DataPropertyName = "MedieDisciplina" });
                dataGridViewReports.Columns.Add(new DataGridViewTextBoxColumn() { HeaderText = "Status Promovare", DataPropertyName = "StatusPromovare" }); 


                var allStudents = _catalogService.GetAllStudents();
                var allNotes = _catalogService.GetAllNotes();

                var reportData = new List<object>();
                const int MIN_NOTA_PROMOVARE = 5; 

                foreach (var student in allStudents)
                {
                    var studentNotesByDiscipline = allNotes
                        .Where(n => n.StudentId == student.Id)
                        .GroupBy(n => n.DisciplinaId)
                        .ToList();

                    if (!studentNotesByDiscipline.Any())
                    {

                        reportData.Add(new
                        {
                            StudentNume = student.Nume,
                            StudentPrenume = student.Prenume,
                            StudentGrupa = student.Grupa,
                            DisciplinaNume = "Fără Note Înregistrate",
                            MedieDisciplina = 0.00,
                            StatusPromovare = "N/A" 
                        });
                    }
                    else
                    {
                        foreach (var group in studentNotesByDiscipline)
                        {
                            double average = group.Average(n => n.ValoareNota);
                            Disciplina disciplina = _catalogService.GetDisciplinaById(group.Key);

                            string statusPromovare = (average >= MIN_NOTA_PROMOVARE) ? "Promovat" : "Nepromovat";

                            reportData.Add(new
                            {
                                StudentNume = student.Nume,
                                StudentPrenume = student.Prenume,
                                StudentGrupa = student.Grupa,
                                DisciplinaNume = disciplina?.Nume ?? "N/A",
                                MedieDisciplina = Math.Round(average, 2),
                                StatusPromovare = statusPromovare 
                            });
                        }
                    }
                }

                dataGridViewReports.DataSource = reportData;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Eroare la generarea raportului (Medii Studenți cu Promovare): {ex.Message}", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExportToCsv_Click(object sender, EventArgs e)
        {
            if (dataGridViewReports.Rows.Count == 0)
            {
                MessageBox.Show("Nu există date de exportat.", "Avertisment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            saveFileDialogCsv.FileName = "RaportCatalog_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".csv";

            if (saveFileDialogCsv.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (StreamWriter sw = new StreamWriter(saveFileDialogCsv.FileName, false, Encoding.UTF8))
                    {
  
                        for (int i = 0; i < dataGridViewReports.Columns.Count; i++)
                        {
                            sw.Write(dataGridViewReports.Columns[i].HeaderText);
                            if (i < dataGridViewReports.Columns.Count - 1)
                            {
                                sw.Write(",");
                            }
                        }
                        sw.WriteLine();

                        foreach (DataGridViewRow row in dataGridViewReports.Rows)
                        {
                            if (!row.IsNewRow)
                            {
                                for (int i = 0; i < dataGridViewReports.Columns.Count; i++)
                                {
                                    string cellValue = row.Cells[i].Value?.ToString() ?? "";
                                    if (cellValue.Contains(",") || cellValue.Contains("\"") || cellValue.Contains("\n"))
                                    {
                                        cellValue = "\"" + cellValue.Replace("\"", "\"\"") + "\"";
                                    }
                                    sw.Write(cellValue);
                                    if (i < dataGridViewReports.Columns.Count - 1)
                                    {
                                        sw.Write(",");
                                    }
                                }
                                sw.WriteLine();
                            }
                        }
                    }
                    MessageBox.Show("Raportul a fost exportat cu succes în CSV!", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Eroare la exportul CSV: {ex.Message}", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}