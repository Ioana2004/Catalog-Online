namespace CatalogNoteUniversitar
{
    partial class GradesForm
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
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            label1 = new Label();
            cmbStudents = new ComboBox();
            cmbDiscipline = new ComboBox();
            label2 = new Label();
            label3 = new Label();
            numNota = new NumericUpDown();
            dtpDataNotarii = new DateTimePicker();
            label4 = new Label();
            dataGridViewGrades = new DataGridView();
            btnDeleteNota = new Button();
            btnUpdateNota = new Button();
            btnAddNota = new Button();
            ((System.ComponentModel.ISupportInitialize)numNota).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewGrades).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(53, 74);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(63, 20);
            label1.TabIndex = 0;
            label1.Text = "Student:";
            label1.Click += label1_Click;
            // 
            // cmbStudents
            // 
            cmbStudents.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStudents.FormattingEnabled = true;
            cmbStudents.Location = new Point(181, 70);
            cmbStudents.Margin = new Padding(4, 5, 4, 5);
            cmbStudents.Name = "cmbStudents";
            cmbStudents.Size = new Size(265, 28);
            cmbStudents.TabIndex = 1;
            cmbStudents.SelectedIndexChanged += cmbStudents_SelectedIndexChanged;
            // 
            // cmbDiscipline
            // 
            cmbDiscipline.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDiscipline.FormattingEnabled = true;
            cmbDiscipline.Location = new Point(181, 110);
            cmbDiscipline.Margin = new Padding(4, 5, 4, 5);
            cmbDiscipline.Name = "cmbDiscipline";
            cmbDiscipline.Size = new Size(265, 28);
            cmbDiscipline.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(53, 114);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(77, 20);
            label2.TabIndex = 2;
            label2.Text = "Disciplină:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(53, 154);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(45, 20);
            label3.TabIndex = 4;
            label3.Text = "Nota:";
            // 
            // numNota
            // 
            numNota.Location = new Point(181, 150);
            numNota.Margin = new Padding(4, 5, 4, 5);
            numNota.Name = "numNota";
            numNota.Size = new Size(93, 27);
            numNota.TabIndex = 5;
            numNota.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // dtpDataNotarii
            // 
            dtpDataNotarii.Location = new Point(181, 190);
            dtpDataNotarii.Margin = new Padding(4, 5, 4, 5);
            dtpDataNotarii.Name = "dtpDataNotarii";
            dtpDataNotarii.Size = new Size(265, 27);
            dtpDataNotarii.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(53, 194);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(91, 20);
            label4.TabIndex = 6;
            label4.Text = "Data notării:";
            // 
            // dataGridViewGrades
            // 
            dataGridViewCellStyle4.BackColor = Color.LightGray;
            dataGridViewGrades.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            dataGridViewGrades.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewGrades.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewGrades.BackgroundColor = Color.WhiteSmoke;
            dataGridViewGrades.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = SystemColors.Control;
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle5.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle5.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            dataGridViewGrades.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            dataGridViewGrades.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.White;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle6.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle6.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            dataGridViewGrades.DefaultCellStyle = dataGridViewCellStyle6;
            dataGridViewGrades.Location = new Point(36, 277);
            dataGridViewGrades.Margin = new Padding(4, 5, 4, 5);
            dataGridViewGrades.MultiSelect = false;
            dataGridViewGrades.Name = "dataGridViewGrades";
            dataGridViewGrades.RowHeadersWidth = 51;
            dataGridViewGrades.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewGrades.Size = new Size(733, 385);
            dataGridViewGrades.TabIndex = 11;
            dataGridViewGrades.CellClick += dataGridViewGrades_CellClick;
            // 
            // btnDeleteDisciplina
            // 
            btnDeleteNota.BackColor = Color.Gainsboro;
            btnDeleteNota.FlatAppearance.BorderSize = 0;
            btnDeleteNota.FlatStyle = FlatStyle.Flat;
            btnDeleteNota.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDeleteNota.ForeColor = Color.Black;
            btnDeleteNota.Location = new Point(586, 172);
            btnDeleteNota.Margin = new Padding(4, 5, 4, 5);
            btnDeleteNota.Name = "btnDeleteDisciplina";
            btnDeleteNota.Size = new Size(127, 50);
            btnDeleteNota.TabIndex = 14;
            btnDeleteNota.Text = "Șterge";
            btnDeleteNota.UseVisualStyleBackColor = false;
            btnDeleteNota.Click += btnDeleteNota_Click;
            // 
            // btnUpdateDisciplina
            // 
            btnUpdateNota.BackColor = Color.Gainsboro;
            btnUpdateNota.FlatAppearance.BorderSize = 0;
            btnUpdateNota.FlatStyle = FlatStyle.Flat;
            btnUpdateNota.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnUpdateNota.ForeColor = Color.Black;
            btnUpdateNota.Location = new Point(586, 113);
            btnUpdateNota.Margin = new Padding(4, 5, 4, 5);
            btnUpdateNota.Name = "btnUpdateDisciplina";
            btnUpdateNota.Size = new Size(127, 50);
            btnUpdateNota.TabIndex = 13;
            btnUpdateNota.Text = "Actualizează";
            btnUpdateNota.UseVisualStyleBackColor = false;
            btnUpdateNota.Click += btnUpdateNota_Click;
            // 
            // btnAddDisciplina
            // 
            btnAddNota.BackColor = Color.Gainsboro;
            btnAddNota.FlatAppearance.BorderSize = 0;
            btnAddNota.FlatStyle = FlatStyle.Flat;
            btnAddNota.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAddNota.ForeColor = Color.Black;
            btnAddNota.Location = new Point(586, 48);
            btnAddNota.Margin = new Padding(4, 5, 4, 5);
            btnAddNota.Name = "btnAddDisciplina";
            btnAddNota.Size = new Size(127, 50);
            btnAddNota.TabIndex = 12;
            btnAddNota.Text = "Adaugă";
            btnAddNota.UseVisualStyleBackColor = true;
            btnAddNota.Click += btnAddNota_Click;
            // 
            // GradesForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(805, 694);
            Controls.Add(btnDeleteNota);
            Controls.Add(btnUpdateNota);
            Controls.Add(btnAddNota);
            Controls.Add(dataGridViewGrades);
            Controls.Add(label4);
            Controls.Add(dtpDataNotarii);
            Controls.Add(numNota);
            Controls.Add(label3);
            Controls.Add(cmbDiscipline);
            Controls.Add(label2);
            Controls.Add(cmbStudents);
            Controls.Add(label1);
            Margin = new Padding(4, 5, 4, 5);
            Name = "GradesForm";
            Text = "Înregistrare și Vizualizare Note";
            ((System.ComponentModel.ISupportInitialize)numNota).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewGrades).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbStudents;
        private System.Windows.Forms.ComboBox cmbDiscipline;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown numNota;
        private System.Windows.Forms.DateTimePicker dtpDataNotarii;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DataGridView dataGridViewGrades;
        private Button btnDeleteNota;
        private Button btnUpdateNota;
        private Button btnAddNota;
    }
}