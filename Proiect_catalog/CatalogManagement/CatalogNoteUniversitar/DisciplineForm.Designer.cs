namespace CatalogNoteUniversitar
{
    partial class DisciplineForm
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
            label1 = new Label();
            txtNumeDisciplina = new TextBox();
            txtAcronim = new TextBox();
            label2 = new Label();
            label3 = new Label();
            cmbTipEvaluare = new ComboBox();
            btnAddDisciplina = new Button();
            btnUpdateDisciplina = new Button();
            btnDeleteDisciplina = new Button();
            dataGridViewDiscipline = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridViewDiscipline).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(70, 75);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(119, 20);
            label1.TabIndex = 0;
            label1.Text = "Nume disciplină:";
            // 
            // txtNumeDisciplina
            // 
            txtNumeDisciplina.Location = new Point(198, 71);
            txtNumeDisciplina.Margin = new Padding(4, 5, 4, 5);
            txtNumeDisciplina.Name = "txtNumeDisciplina";
            txtNumeDisciplina.Size = new Size(265, 27);
            txtNumeDisciplina.TabIndex = 1;
            // 
            // txtAcronim
            // 
            txtAcronim.Location = new Point(198, 111);
            txtAcronim.Margin = new Padding(4, 5, 4, 5);
            txtAcronim.Name = "txtAcronim";
            txtAcronim.Size = new Size(265, 27);
            txtAcronim.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(70, 115);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(68, 20);
            label2.TabIndex = 2;
            label2.Text = "Acronim:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(70, 155);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(93, 20);
            label3.TabIndex = 4;
            label3.Text = "Tip evaluare:";
            // 
            // cmbTipEvaluare
            // 
            cmbTipEvaluare.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipEvaluare.FormattingEnabled = true;
            cmbTipEvaluare.Location = new Point(198, 151);
            cmbTipEvaluare.Margin = new Padding(4, 5, 4, 5);
            cmbTipEvaluare.Name = "cmbTipEvaluare";
            cmbTipEvaluare.Size = new Size(265, 28);
            cmbTipEvaluare.TabIndex = 5;
            // 
            // btnAddDisciplina
            // 
            btnAddDisciplina.Location = new Point(599, 38);
            btnAddDisciplina.Margin = new Padding(4, 5, 4, 5);
            btnAddDisciplina.Name = "btnAddDisciplina";
            btnAddDisciplina.Size = new Size(127, 50);
            btnAddDisciplina.TabIndex = 6;
            btnAddDisciplina.Text = "Adaugă";
            btnAddDisciplina.UseVisualStyleBackColor = true;
            btnAddDisciplina.Click += btnAddDisciplina_Click;
            btnAddDisciplina.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAddDisciplina.BackColor = Color.Gainsboro;
            btnAddDisciplina.FlatStyle = FlatStyle.Flat;
            btnAddDisciplina.FlatAppearance.BorderSize = 0;
            btnAddDisciplina.ForeColor = Color.Black;
            // 
            // btnUpdateDisciplina
            // 
            btnUpdateDisciplina.Location = new Point(599, 103);
            btnUpdateDisciplina.Margin = new Padding(4, 5, 4, 5);
            btnUpdateDisciplina.Name = "btnUpdateDisciplina";
            btnUpdateDisciplina.Size = new Size(127, 50);
            btnUpdateDisciplina.TabIndex = 7;
            btnUpdateDisciplina.Text = "Actualizează";
            btnUpdateDisciplina.UseVisualStyleBackColor = true;
            btnUpdateDisciplina.Click += btnUpdateDisciplina_Click;
            btnUpdateDisciplina.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnUpdateDisciplina.BackColor = Color.Gainsboro;
            btnUpdateDisciplina.FlatStyle = FlatStyle.Flat;
            btnUpdateDisciplina.FlatAppearance.BorderSize = 0;
            btnUpdateDisciplina.ForeColor = Color.Black;
            // 
            // btnDeleteDisciplina
            // 
            btnDeleteDisciplina.Location = new Point(599, 162);
            btnDeleteDisciplina.Margin = new Padding(4, 5, 4, 5);
            btnDeleteDisciplina.Name = "btnDeleteDisciplina";
            btnDeleteDisciplina.Size = new Size(127, 50);
            btnDeleteDisciplina.TabIndex = 8;
            btnDeleteDisciplina.Text = "Șterge";
            btnDeleteDisciplina.UseVisualStyleBackColor = true;
            btnDeleteDisciplina.Click += btnDeleteDisciplina_Click;
            btnDeleteDisciplina.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDeleteDisciplina.BackColor = Color.Gainsboro;
            btnDeleteDisciplina.FlatStyle = FlatStyle.Flat;
            btnDeleteDisciplina.FlatAppearance.BorderSize = 0;
            btnDeleteDisciplina.ForeColor = Color.Black;
            // 
            // dataGridViewDiscipline
            // 
            dataGridViewDiscipline.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewDiscipline.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewDiscipline.Location = new Point(36, 246);
            dataGridViewDiscipline.Margin = new Padding(4, 5, 4, 5);
            dataGridViewDiscipline.Name = "dataGridViewDiscipline";
            dataGridViewDiscipline.RowHeadersWidth = 51;
            dataGridViewDiscipline.Size = new Size(733, 385);
            dataGridViewDiscipline.TabIndex = 9;
            dataGridViewDiscipline.CellClick += dataGridViewDiscipline_CellClick; dataGridViewDiscipline.BackgroundColor = Color.WhiteSmoke;
            dataGridViewDiscipline.BorderStyle = BorderStyle.None;
            dataGridViewDiscipline.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dataGridViewDiscipline.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dataGridViewDiscipline.DefaultCellStyle.BackColor = Color.White;
            dataGridViewDiscipline.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray;
            dataGridViewDiscipline.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewDiscipline.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewDiscipline.MultiSelect = false;
            // 
            // DisciplineForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(805, 694);
            Controls.Add(dataGridViewDiscipline);
            Controls.Add(btnDeleteDisciplina);
            Controls.Add(btnUpdateDisciplina);
            Controls.Add(btnAddDisciplina);
            Controls.Add(cmbTipEvaluare);
            Controls.Add(label3);
            Controls.Add(txtAcronim);
            Controls.Add(label2);
            Controls.Add(txtNumeDisciplina);
            Controls.Add(label1);
            Margin = new Padding(4, 5, 4, 5);
            Name = "DisciplineForm";
            Text = "Administrare Discipline";
            ((System.ComponentModel.ISupportInitialize)dataGridViewDiscipline).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtNumeDisciplina;
        private System.Windows.Forms.TextBox txtAcronim;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cmbTipEvaluare;
        private System.Windows.Forms.Button btnAddDisciplina;
        private System.Windows.Forms.Button btnUpdateDisciplina;
        private System.Windows.Forms.Button btnDeleteDisciplina;
        private System.Windows.Forms.DataGridView dataGridViewDiscipline;
    }
}