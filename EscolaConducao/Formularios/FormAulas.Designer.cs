namespace EscolaConducao.Formularios
{
    partial class FormAulas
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
            this.lblDia = new System.Windows.Forms.Label();
            this.dtpDia = new System.Windows.Forms.DateTimePicker();
            this.dgvAulas = new System.Windows.Forms.DataGridView();
            this.grpPresencas = new System.Windows.Forms.GroupBox();
            this.dgvAlunos = new System.Windows.Forms.DataGridView();
            this.lblPresenca = new System.Windows.Forms.Label();
            this.cmbPresenca = new System.Windows.Forms.ComboBox();
            this.lblNota = new System.Windows.Forms.Label();
            this.cmbNota = new System.Windows.Forms.ComboBox();
            this.lblObservacoes = new System.Windows.Forms.Label();
            this.txtObservacoes = new System.Windows.Forms.TextBox();
            this.btnRegistar = new System.Windows.Forms.Button();
            this.grpPresencas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAulas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAlunos)).BeginInit();
            this.SuspendLayout();
            // 
            // lblDia
            // 
            this.lblDia.AutoSize = true;
            this.lblDia.Location = new System.Drawing.Point(12, 16);
            this.lblDia.Name = "lblDia";
            this.lblDia.Size = new System.Drawing.Size(22, 13);
            this.lblDia.TabIndex = 0;
            this.lblDia.Text = "Dia";
            // 
            // dtpDia
            // 
            this.dtpDia.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDia.Location = new System.Drawing.Point(45, 12);
            this.dtpDia.Name = "dtpDia";
            this.dtpDia.Size = new System.Drawing.Size(110, 20);
            this.dtpDia.TabIndex = 1;
            this.dtpDia.ValueChanged += new System.EventHandler(this.dtpDia_ValueChanged);
            // 
            // dgvAulas
            // 
            this.dgvAulas.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvAulas.AllowUserToAddRows = false;
            this.dgvAulas.AllowUserToDeleteRows = false;
            this.dgvAulas.AllowUserToResizeRows = false;
            this.dgvAulas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAulas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAulas.Location = new System.Drawing.Point(12, 42);
            this.dgvAulas.MultiSelect = false;
            this.dgvAulas.Name = "dgvAulas";
            this.dgvAulas.ReadOnly = true;
            this.dgvAulas.RowHeadersVisible = false;
            this.dgvAulas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAulas.Size = new System.Drawing.Size(876, 190);
            this.dgvAulas.TabIndex = 2;
            this.dgvAulas.SelectionChanged += new System.EventHandler(this.dgvAulas_SelectionChanged);
            // 
            // grpPresencas
            // 
            this.grpPresencas.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpPresencas.Controls.Add(this.dgvAlunos);
            this.grpPresencas.Controls.Add(this.lblPresenca);
            this.grpPresencas.Controls.Add(this.cmbPresenca);
            this.grpPresencas.Controls.Add(this.lblNota);
            this.grpPresencas.Controls.Add(this.cmbNota);
            this.grpPresencas.Controls.Add(this.lblObservacoes);
            this.grpPresencas.Controls.Add(this.txtObservacoes);
            this.grpPresencas.Controls.Add(this.btnRegistar);
            this.grpPresencas.Location = new System.Drawing.Point(12, 242);
            this.grpPresencas.Name = "grpPresencas";
            this.grpPresencas.Size = new System.Drawing.Size(876, 306);
            this.grpPresencas.TabIndex = 3;
            this.grpPresencas.TabStop = false;
            this.grpPresencas.Text = "Presenças da aula selecionada";
            // 
            // dgvAlunos
            // 
            this.dgvAlunos.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvAlunos.AllowUserToAddRows = false;
            this.dgvAlunos.AllowUserToDeleteRows = false;
            this.dgvAlunos.AllowUserToResizeRows = false;
            this.dgvAlunos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAlunos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAlunos.Location = new System.Drawing.Point(12, 22);
            this.dgvAlunos.MultiSelect = false;
            this.dgvAlunos.Name = "dgvAlunos";
            this.dgvAlunos.ReadOnly = true;
            this.dgvAlunos.RowHeadersVisible = false;
            this.dgvAlunos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAlunos.Size = new System.Drawing.Size(560, 270);
            this.dgvAlunos.TabIndex = 4;
            // 
            // lblPresenca
            // 
            this.lblPresenca.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPresenca.AutoSize = true;
            this.lblPresenca.Location = new System.Drawing.Point(584, 28);
            this.lblPresenca.Name = "lblPresenca";
            this.lblPresenca.Size = new System.Drawing.Size(50, 13);
            this.lblPresenca.TabIndex = 5;
            this.lblPresenca.Text = "Presença";
            // 
            // cmbPresenca
            // 
            this.cmbPresenca.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbPresenca.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPresenca.FormattingEnabled = true;
            this.cmbPresenca.Location = new System.Drawing.Point(664, 25);
            this.cmbPresenca.Name = "cmbPresenca";
            this.cmbPresenca.Size = new System.Drawing.Size(120, 21);
            this.cmbPresenca.TabIndex = 6;
            // 
            // lblNota
            // 
            this.lblNota.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblNota.AutoSize = true;
            this.lblNota.Location = new System.Drawing.Point(584, 58);
            this.lblNota.Name = "lblNota";
            this.lblNota.Size = new System.Drawing.Size(73, 13);
            this.lblNota.TabIndex = 7;
            this.lblNota.Text = "Nota (1 a 5)";
            // 
            // cmbNota
            // 
            this.cmbNota.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbNota.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbNota.FormattingEnabled = true;
            this.cmbNota.Location = new System.Drawing.Point(664, 55);
            this.cmbNota.Name = "cmbNota";
            this.cmbNota.Size = new System.Drawing.Size(60, 21);
            this.cmbNota.TabIndex = 8;
            // 
            // lblObservacoes
            // 
            this.lblObservacoes.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblObservacoes.AutoSize = true;
            this.lblObservacoes.Location = new System.Drawing.Point(584, 88);
            this.lblObservacoes.Name = "lblObservacoes";
            this.lblObservacoes.Size = new System.Drawing.Size(67, 13);
            this.lblObservacoes.TabIndex = 9;
            this.lblObservacoes.Text = "Observações";
            // 
            // txtObservacoes
            // 
            this.txtObservacoes.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtObservacoes.Location = new System.Drawing.Point(584, 106);
            this.txtObservacoes.MaxLength = 300;
            this.txtObservacoes.Multiline = true;
            this.txtObservacoes.Name = "txtObservacoes";
            this.txtObservacoes.Size = new System.Drawing.Size(278, 110);
            this.txtObservacoes.TabIndex = 10;
            // 
            // btnRegistar
            // 
            this.btnRegistar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRegistar.Location = new System.Drawing.Point(584, 228);
            this.btnRegistar.Name = "btnRegistar";
            this.btnRegistar.Size = new System.Drawing.Size(278, 30);
            this.btnRegistar.TabIndex = 11;
            this.btnRegistar.Text = "Registar a presença do aluno selecionado";
            this.btnRegistar.UseVisualStyleBackColor = true;
            this.btnRegistar.Click += new System.EventHandler(this.btnRegistar_Click);
            // 
            // FormAulas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 560);
            this.Controls.Add(this.lblDia);
            this.Controls.Add(this.dtpDia);
            this.Controls.Add(this.dgvAulas);
            this.Controls.Add(this.grpPresencas);
            this.MinimumSize = new System.Drawing.Size(916, 599);
            this.Name = "FormAulas";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Realização de aulas";
            this.Load += new System.EventHandler(this.FormAulas_Load);
            this.grpPresencas.ResumeLayout(false);
            this.grpPresencas.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAulas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAlunos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblDia;
        private System.Windows.Forms.DateTimePicker dtpDia;
        private System.Windows.Forms.DataGridView dgvAulas;
        private System.Windows.Forms.GroupBox grpPresencas;
        private System.Windows.Forms.DataGridView dgvAlunos;
        private System.Windows.Forms.Label lblPresenca;
        private System.Windows.Forms.ComboBox cmbPresenca;
        private System.Windows.Forms.Label lblNota;
        private System.Windows.Forms.ComboBox cmbNota;
        private System.Windows.Forms.Label lblObservacoes;
        private System.Windows.Forms.TextBox txtObservacoes;
        private System.Windows.Forms.Button btnRegistar;
    }
}
