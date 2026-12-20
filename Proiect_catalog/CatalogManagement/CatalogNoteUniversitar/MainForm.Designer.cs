namespace CatalogNoteUniversitar
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            btnManageStudents = new Button();
            btnManageDiscipline = new Button();
            btnManageGrades = new Button();
            label1 = new Label();
            btnReports = new Button();
            SuspendLayout();
            // 
            // btnManageStudents
            // 
            btnManageStudents.BackColor = Color.LightGray;
            btnManageStudents.FlatStyle = FlatStyle.Flat;
            btnManageStudents.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnManageStudents.Location = new Point(133, 154);
            btnManageStudents.Margin = new Padding(4, 5, 4, 5);
            btnManageStudents.Name = "btnManageStudents";
            btnManageStudents.Size = new Size(267, 69);
            btnManageStudents.TabIndex = 0;
            btnManageStudents.Text = "Administrare Studenți";
            btnManageStudents.UseVisualStyleBackColor = false;
            btnManageStudents.Click += btnManageStudents_Click;
            // 
            // btnManageDiscipline
            // 
            btnManageDiscipline.BackColor = Color.LightGray;
            btnManageDiscipline.FlatStyle = FlatStyle.Flat;
            btnManageDiscipline.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnManageDiscipline.Location = new Point(133, 238);
            btnManageDiscipline.Margin = new Padding(4, 5, 4, 5);
            btnManageDiscipline.Name = "btnManageDiscipline";
            btnManageDiscipline.Size = new Size(267, 69);
            btnManageDiscipline.TabIndex = 1;
            btnManageDiscipline.Text = "Administrare Discipline";
            btnManageDiscipline.UseVisualStyleBackColor = false;
            btnManageDiscipline.Click += btnManageDiscipline_Click;
            // 
            // btnManageGrades
            // 
            btnManageGrades.BackColor = Color.LightGray;
            btnManageGrades.FlatStyle = FlatStyle.Flat;
            btnManageGrades.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnManageGrades.Location = new Point(133, 323);
            btnManageGrades.Margin = new Padding(4, 5, 4, 5);
            btnManageGrades.Name = "btnManageGrades";
            btnManageGrades.Size = new Size(267, 69);
            btnManageGrades.TabIndex = 2;
            btnManageGrades.Text = "Administrare Note";
            btnManageGrades.UseVisualStyleBackColor = false;
            btnManageGrades.Click += btnManageGrades_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(136, 66);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(252, 46);
            label1.TabIndex = 3;
            label1.Text = "Catalog online";
            // 
            // btnReports
            // 
            btnReports.BackColor = Color.LightGray;
            btnReports.FlatStyle = FlatStyle.Flat;
            btnReports.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnReports.Location = new Point(133, 408);
            btnReports.Margin = new Padding(4, 5, 4, 5);
            btnReports.Name = "btnReports";
            btnReports.Size = new Size(267, 69);
            btnReports.TabIndex = 4;
            btnReports.Text = "Rapoarte";
            btnReports.UseVisualStyleBackColor = false;
            btnReports.Click += btnReports_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(533, 569);
            Controls.Add(btnReports);
            Controls.Add(label1);
            Controls.Add(btnManageGrades);
            Controls.Add(btnManageDiscipline);
            Controls.Add(btnManageStudents);
            Margin = new Padding(4, 5, 4, 5);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Meniu";
            Load += MainForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Button btnManageStudents;
        private System.Windows.Forms.Button btnManageDiscipline;
        private System.Windows.Forms.Button btnManageGrades;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnReports;
    }
}
