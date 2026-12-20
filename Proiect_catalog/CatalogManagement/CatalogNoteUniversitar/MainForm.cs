using System;
using System.Windows.Forms;
using CatalogNoteUniversitar.Services; 

namespace CatalogNoteUniversitar
{
    public partial class MainForm : Form
    {

        private readonly CatalogService _catalogService;

        public MainForm()
        {
            InitializeComponent();

            _catalogService = new CatalogService();
        }

        private void btnManageStudents_Click(object sender, EventArgs e)
        {

            StudentsForm studentsForm = new StudentsForm(_catalogService);
            studentsForm.ShowDialog();

        }

        private void btnManageDiscipline_Click(object sender, EventArgs e)
        {

            DisciplineForm disciplineForm = new DisciplineForm(_catalogService);
            disciplineForm.ShowDialog();
        }


        private void btnManageGrades_Click(object sender, EventArgs e)
        {

            GradesForm gradesForm = new GradesForm(_catalogService);
            gradesForm.ShowDialog();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            ReportsForm reportsForm = new ReportsForm(_catalogService);
            reportsForm.ShowDialog();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }
    }
}