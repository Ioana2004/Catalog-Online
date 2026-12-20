namespace CatalogNoteUniversitar
{
    partial class StudentsForm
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            label1 = new Label();
            txtNume = new TextBox();
            txtPrenume = new TextBox();
            label2 = new Label();
            txtEmail = new TextBox();
            label3 = new Label();
            txtGrupa = new TextBox();
            label4 = new Label();
            dataGridViewStudents = new DataGridView();
            btnDeleteStudent = new Button();
            btnUpdateStudent = new Button();
            btnAddStudent = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewStudents).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(65, 78);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(52, 20);
            label1.TabIndex = 0;
            label1.Text = "Nume:";
            // 
            // txtNume
            // 
            txtNume.BackColor = Color.White;
            txtNume.Font = new Font("Segoe UI", 10F);
            txtNume.ForeColor = Color.Black;
            txtNume.Location = new Point(152, 74);
            txtNume.Margin = new Padding(4, 5, 4, 5);
            txtNume.Name = "txtNume";
            txtNume.Size = new Size(265, 30);
            txtNume.TabIndex = 1;
            // 
            // txtPrenume
            // 
            txtPrenume.BackColor = Color.White;
            txtPrenume.Font = new Font("Segoe UI", 10F);
            txtPrenume.ForeColor = Color.Black;
            txtPrenume.Location = new Point(152, 114);
            txtPrenume.Margin = new Padding(4, 5, 4, 5);
            txtPrenume.Name = "txtPrenume";
            txtPrenume.Size = new Size(265, 30);
            txtPrenume.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(65, 118);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(70, 20);
            label2.TabIndex = 2;
            label2.Text = "Prenume:";
            // 
            // txtEmail
            // 
            txtEmail.BackColor = Color.White;
            txtEmail.Font = new Font("Segoe UI", 10F);
            txtEmail.ForeColor = Color.Black;
            txtEmail.Location = new Point(152, 154);
            txtEmail.Margin = new Padding(4, 5, 4, 5);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(265, 30);
            txtEmail.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(65, 158);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(49, 20);
            label3.TabIndex = 4;
            label3.Text = "Email:";
            // 
            // txtGrupa
            // 
            txtGrupa.BackColor = Color.White;
            txtGrupa.Font = new Font("Segoe UI", 10F);
            txtGrupa.ForeColor = Color.Black;
            txtGrupa.Location = new Point(152, 194);
            txtGrupa.Margin = new Padding(4, 5, 4, 5);
            txtGrupa.Name = "txtGrupa";
            txtGrupa.Size = new Size(265, 30);
            txtGrupa.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(65, 198);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(52, 20);
            label4.TabIndex = 6;
            label4.Text = "Grupa:";
            // 
            // dataGridViewStudents
            // 
            dataGridViewCellStyle1.BackColor = Color.LightGray;
            dataGridViewStudents.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewStudents.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewStudents.BackgroundColor = Color.WhiteSmoke;
            dataGridViewStudents.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Control;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dataGridViewStudents.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dataGridViewStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dataGridViewStudents.DefaultCellStyle = dataGridViewCellStyle3;
            dataGridViewStudents.Location = new Point(36, 277);
            dataGridViewStudents.Margin = new Padding(4, 5, 4, 5);
            dataGridViewStudents.MultiSelect = false;
            dataGridViewStudents.Name = "dataGridViewStudents";
            dataGridViewStudents.RowHeadersWidth = 51;
            dataGridViewStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewStudents.Size = new Size(733, 385);
            dataGridViewStudents.TabIndex = 11;
            dataGridViewStudents.CellClick += dataGridViewStudents_CellClick;
            // 
            // btnDeleteDisciplina
            // 
            btnDeleteStudent.BackColor = Color.Gainsboro;
            btnDeleteStudent.FlatAppearance.BorderSize = 0;
            btnDeleteStudent.FlatStyle = FlatStyle.Flat;
            btnDeleteStudent.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDeleteStudent.ForeColor = Color.Black;
            btnDeleteStudent.Location = new Point(572, 175);
            btnDeleteStudent.Margin = new Padding(4, 5, 4, 5);
            btnDeleteStudent.Name = "btnDeleteStudent";
            btnDeleteStudent.Size = new Size(127, 50);
            btnDeleteStudent.TabIndex = 14;
            btnDeleteStudent.Text = "Șterge";
            btnDeleteStudent.UseVisualStyleBackColor = false;
            btnDeleteStudent.Click += btnDeleteStudent_Click;
            // 
            // btnUpdateDisciplina
            // 
            btnUpdateStudent.BackColor = Color.Gainsboro;
            btnUpdateStudent.FlatAppearance.BorderSize = 0;
            btnUpdateStudent.FlatStyle = FlatStyle.Flat;
            btnUpdateStudent.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnUpdateStudent.ForeColor = Color.Black;
            btnUpdateStudent.Location = new Point(572, 116);
            btnUpdateStudent.Margin = new Padding(4, 5, 4, 5);
            btnUpdateStudent.Name = "btnUpdateDisciplina";
            btnUpdateStudent.Size = new Size(127, 50);
            btnUpdateStudent.TabIndex = 13;
            btnUpdateStudent.Text = "Actualizează";
            btnUpdateStudent.UseVisualStyleBackColor = false;
            btnUpdateStudent.Click += btnUpdateStudent_Click;
            // 
            // btnAddDisciplina
            // 
            btnAddStudent.BackColor = Color.Gainsboro;
            btnAddStudent.FlatAppearance.BorderSize = 0;
            btnAddStudent.FlatStyle = FlatStyle.Flat;
            btnAddStudent.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAddStudent.ForeColor = Color.Black;
            btnAddStudent.Location = new Point(572, 51);
            btnAddStudent.Margin = new Padding(4, 5, 4, 5);
            btnAddStudent.Name = "btnAddDisciplina";
            btnAddStudent.Size = new Size(127, 50);
            btnAddStudent.TabIndex = 12;
            btnAddStudent.Text = "Adaugă";
            btnAddStudent.UseVisualStyleBackColor = false;
            btnAddStudent.Click += btnAddStudent_Click;
            // 
            // StudentsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(805, 694);
            Controls.Add(btnDeleteStudent);
            Controls.Add(btnUpdateStudent);
            Controls.Add(btnAddStudent);
            Controls.Add(dataGridViewStudents);
            Controls.Add(txtGrupa);
            Controls.Add(label4);
            Controls.Add(txtEmail);
            Controls.Add(label3);
            Controls.Add(txtPrenume);
            Controls.Add(label2);
            Controls.Add(txtNume);
            Controls.Add(label1);
            Margin = new Padding(4, 5, 4, 5);
            Name = "StudentsForm";
            Text = "Administrare Studenți";
            ((System.ComponentModel.ISupportInitialize)dataGridViewStudents).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtNume;
        private System.Windows.Forms.TextBox txtPrenume;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtGrupa;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DataGridView dataGridViewStudents;
        private Button btnDeleteStudent;
        private Button btnUpdateStudent;
        private Button btnAddStudent;
    }
}