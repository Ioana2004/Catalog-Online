namespace CatalogNoteUniversitar
{
    partial class ReportsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            gbReports = new GroupBox();
            btnExportToCsv = new Button();
            btnGenerateReport = new Button();
            rbStudentGradesAverage = new RadioButton();
            rbAllStudentsWithGrades = new RadioButton();
            dataGridViewReports = new DataGridView();
            saveFileDialogCsv = new SaveFileDialog();
            gbReports.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewReports).BeginInit();
            SuspendLayout();
            // 
            // gbReports
            // 
            gbReports.Controls.Add(btnExportToCsv);
            gbReports.Controls.Add(btnGenerateReport);
            gbReports.Controls.Add(rbStudentGradesAverage);
            gbReports.Controls.Add(rbAllStudentsWithGrades);
            gbReports.Location = new Point(273, 38);
            gbReports.Margin = new Padding(4, 5, 4, 5);
            gbReports.Name = "gbReports";
            gbReports.Padding = new Padding(4, 5, 4, 5);
            gbReports.Size = new Size(516, 231);
            gbReports.TabIndex = 0;
            gbReports.TabStop = false;
            gbReports.Text = "Opțiuni Raport";
            // 
            // btnExportToCsv
            // 
            btnExportToCsv.Location = new Point(319, 59);
            btnExportToCsv.Margin = new Padding(4, 5, 4, 5);
            btnExportToCsv.Name = "btnExportToCsv";
            btnExportToCsv.Size = new Size(151, 50);
            btnExportToCsv.TabIndex = 3;
            btnExportToCsv.Text = "Exportă în CSV";
            btnExportToCsv.UseVisualStyleBackColor = true;
            btnExportToCsv.Click += btnExportToCsv_Click;
            // 
            // btnGenerateReport
            // 
            btnGenerateReport.Location = new Point(319, 119);
            btnGenerateReport.Margin = new Padding(4, 5, 4, 5);
            btnGenerateReport.Name = "btnGenerateReport";
            btnGenerateReport.Size = new Size(151, 50);
            btnGenerateReport.TabIndex = 2;
            btnGenerateReport.Text = "Generează Raport";
            btnGenerateReport.UseVisualStyleBackColor = true;
            btnGenerateReport.Click += btnGenerateReport_Click;
            // 
            // rbStudentGradesAverage
            // 
            rbStudentGradesAverage.AutoSize = true;
            rbStudentGradesAverage.Location = new Point(61, 124);
            rbStudentGradesAverage.Margin = new Padding(4, 5, 4, 5);
            rbStudentGradesAverage.Name = "rbStudentGradesAverage";
            rbStudentGradesAverage.Size = new Size(185, 24);
            rbStudentGradesAverage.TabIndex = 1;
            rbStudentGradesAverage.Text = "Situație Școlară (Medii)";
            rbStudentGradesAverage.UseVisualStyleBackColor = true;
            // 
            // rbAllStudentsWithGrades
            // 
            rbAllStudentsWithGrades.AutoSize = true;
            rbAllStudentsWithGrades.Checked = true;
            rbAllStudentsWithGrades.Location = new Point(61, 78);
            rbAllStudentsWithGrades.Margin = new Padding(4, 5, 4, 5);
            rbAllStudentsWithGrades.Name = "rbAllStudentsWithGrades";
            rbAllStudentsWithGrades.Size = new Size(174, 24);
            rbAllStudentsWithGrades.TabIndex = 0;
            rbAllStudentsWithGrades.TabStop = true;
            rbAllStudentsWithGrades.Text = "Toți Studenții cu Note";
            rbAllStudentsWithGrades.UseVisualStyleBackColor = true;
            // 
            // dataGridViewReports
            // 
            dataGridViewReports.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewReports.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewReports.Location = new Point(33, 292);
            dataGridViewReports.Margin = new Padding(4, 5, 4, 5);
            dataGridViewReports.Name = "dataGridViewReports";
            dataGridViewReports.RowHeadersWidth = 51;
            dataGridViewReports.Size = new Size(1000, 538);
            dataGridViewReports.TabIndex = 1;
            // 
            // ReportsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1067, 863);
            Controls.Add(dataGridViewReports);
            Controls.Add(gbReports);
            Margin = new Padding(4, 5, 4, 5);
            Name = "ReportsForm";
            Text = "Rapoarte Catalog Universitar";
            gbReports.ResumeLayout(false);
            gbReports.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewReports).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbReports;
        private System.Windows.Forms.Button btnExportToCsv;
        private System.Windows.Forms.Button btnGenerateReport;
        private System.Windows.Forms.RadioButton rbStudentGradesAverage;
        private System.Windows.Forms.RadioButton rbAllStudentsWithGrades;
        private System.Windows.Forms.DataGridView dataGridViewReports;
        private System.Windows.Forms.SaveFileDialog saveFileDialogCsv;
    }
}