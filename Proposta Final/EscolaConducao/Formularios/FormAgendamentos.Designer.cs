namespace EscolaConducao.Formularios
{
    partial class FormAgendamentos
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
            this.grpMarcar = new System.Windows.Forms.GroupBox();
            this.lblTipo = new System.Windows.Forms.Label();
            this.cmbTipo = new System.Windows.Forms.ComboBox();
            this.lblCategoria = new System.Windows.Forms.Label();
            this.cmbCategoria = new System.Windows.Forms.ComboBox();
            this.lblInstrutor = new System.Windows.Forms.Label();
            this.cmbInstrutor = new System.Windows.Forms.ComboBox();
            this.lblVeiculo = new System.Windows.Forms.Label();
            this.cmbVeiculo = new System.Windows.Forms.ComboBox();
            this.lblBloco = new System.Windows.Forms.Label();
            this.cmbBloco = new System.Windows.Forms.ComboBox();
            this.lblAluno = new System.Windows.Forms.Label();
            this.cmbAluno = new System.Windows.Forms.ComboBox();
            this.btnMarcar = new System.Windows.Forms.Button();
            this.grpAlunos = new System.Windows.Forms.GroupBox();
            this.dgvAlunosAula = new System.Windows.Forms.DataGridView();
            this.lblOutroAluno = new System.Windows.Forms.Label();
            this.cmbOutroAluno = new System.Windows.Forms.ComboBox();
            this.btnAdicionar = new System.Windows.Forms.Button();
            this.btnRemover = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.grpMarcar.SuspendLayout();
            this.grpAlunos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAulas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAlunosAula)).BeginInit();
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
            this.dgvAulas.Size = new System.Drawing.Size(650, 250);
            this.dgvAulas.TabIndex = 2;
            this.dgvAulas.SelectionChanged += new System.EventHandler(this.dgvAulas_SelectionChanged);
            // 
            // grpMarcar
            // 
            this.grpMarcar.Controls.Add(this.lblTipo);
            this.grpMarcar.Controls.Add(this.cmbTipo);
            this.grpMarcar.Controls.Add(this.lblCategoria);
            this.grpMarcar.Controls.Add(this.cmbCategoria);
            this.grpMarcar.Controls.Add(this.lblInstrutor);
            this.grpMarcar.Controls.Add(this.cmbInstrutor);
            this.grpMarcar.Controls.Add(this.lblVeiculo);
            this.grpMarcar.Controls.Add(this.cmbVeiculo);
            this.grpMarcar.Controls.Add(this.lblBloco);
            this.grpMarcar.Controls.Add(this.cmbBloco);
            this.grpMarcar.Controls.Add(this.lblAluno);
            this.grpMarcar.Controls.Add(this.cmbAluno);
            this.grpMarcar.Controls.Add(this.btnMarcar);
            this.grpMarcar.Location = new System.Drawing.Point(674, 12);
            this.grpMarcar.Name = "grpMarcar";
            this.grpMarcar.Size = new System.Drawing.Size(314, 280);
            this.grpMarcar.TabIndex = 3;
            this.grpMarcar.TabStop = false;
            this.grpMarcar.Text = "Marcar aula neste dia";
            // 
            // lblTipo
            // 
            this.lblTipo.AutoSize = true;
            this.lblTipo.Location = new System.Drawing.Point(12, 28);
            this.lblTipo.Name = "lblTipo";
            this.lblTipo.Size = new System.Drawing.Size(28, 13);
            this.lblTipo.TabIndex = 4;
            this.lblTipo.Text = "Tipo";
            // 
            // cmbTipo
            // 
            this.cmbTipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipo.FormattingEnabled = true;
            this.cmbTipo.Location = new System.Drawing.Point(90, 25);
            this.cmbTipo.Name = "cmbTipo";
            this.cmbTipo.Size = new System.Drawing.Size(210, 21);
            this.cmbTipo.TabIndex = 5;
            this.cmbTipo.SelectedIndexChanged += new System.EventHandler(this.cmbTipo_SelectedIndexChanged);
            // 
            // lblCategoria
            // 
            this.lblCategoria.AutoSize = true;
            this.lblCategoria.Location = new System.Drawing.Point(12, 58);
            this.lblCategoria.Name = "lblCategoria";
            this.lblCategoria.Size = new System.Drawing.Size(56, 13);
            this.lblCategoria.TabIndex = 6;
            this.lblCategoria.Text = "Categoria";
            // 
            // cmbCategoria
            // 
            this.cmbCategoria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategoria.FormattingEnabled = true;
            this.cmbCategoria.Location = new System.Drawing.Point(90, 55);
            this.cmbCategoria.Name = "cmbCategoria";
            this.cmbCategoria.Size = new System.Drawing.Size(210, 21);
            this.cmbCategoria.TabIndex = 7;
            this.cmbCategoria.SelectedIndexChanged += new System.EventHandler(this.cmbCategoria_SelectedIndexChanged);
            // 
            // lblInstrutor
            // 
            this.lblInstrutor.AutoSize = true;
            this.lblInstrutor.Location = new System.Drawing.Point(12, 88);
            this.lblInstrutor.Name = "lblInstrutor";
            this.lblInstrutor.Size = new System.Drawing.Size(56, 13);
            this.lblInstrutor.TabIndex = 8;
            this.lblInstrutor.Text = "Instrutor";
            // 
            // cmbInstrutor
            // 
            this.cmbInstrutor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbInstrutor.FormattingEnabled = true;
            this.cmbInstrutor.Location = new System.Drawing.Point(90, 85);
            this.cmbInstrutor.Name = "cmbInstrutor";
            this.cmbInstrutor.Size = new System.Drawing.Size(210, 21);
            this.cmbInstrutor.TabIndex = 9;
            // 
            // lblVeiculo
            // 
            this.lblVeiculo.AutoSize = true;
            this.lblVeiculo.Location = new System.Drawing.Point(12, 118);
            this.lblVeiculo.Name = "lblVeiculo";
            this.lblVeiculo.Size = new System.Drawing.Size(45, 13);
            this.lblVeiculo.TabIndex = 10;
            this.lblVeiculo.Text = "Veículo";
            // 
            // cmbVeiculo
            // 
            this.cmbVeiculo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVeiculo.FormattingEnabled = true;
            this.cmbVeiculo.Location = new System.Drawing.Point(90, 115);
            this.cmbVeiculo.Name = "cmbVeiculo";
            this.cmbVeiculo.Size = new System.Drawing.Size(210, 21);
            this.cmbVeiculo.TabIndex = 11;
            // 
            // lblBloco
            // 
            this.lblBloco.AutoSize = true;
            this.lblBloco.Location = new System.Drawing.Point(12, 148);
            this.lblBloco.Name = "lblBloco";
            this.lblBloco.Size = new System.Drawing.Size(34, 13);
            this.lblBloco.TabIndex = 12;
            this.lblBloco.Text = "Bloco";
            // 
            // cmbBloco
            // 
            this.cmbBloco.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBloco.FormattingEnabled = true;
            this.cmbBloco.Location = new System.Drawing.Point(90, 145);
            this.cmbBloco.Name = "cmbBloco";
            this.cmbBloco.Size = new System.Drawing.Size(210, 21);
            this.cmbBloco.TabIndex = 13;
            // 
            // lblAluno
            // 
            this.lblAluno.AutoSize = true;
            this.lblAluno.Location = new System.Drawing.Point(12, 178);
            this.lblAluno.Name = "lblAluno";
            this.lblAluno.Size = new System.Drawing.Size(34, 13);
            this.lblAluno.TabIndex = 14;
            this.lblAluno.Text = "Aluno";
            // 
            // cmbAluno
            // 
            this.cmbAluno.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAluno.FormattingEnabled = true;
            this.cmbAluno.Location = new System.Drawing.Point(90, 175);
            this.cmbAluno.Name = "cmbAluno";
            this.cmbAluno.Size = new System.Drawing.Size(210, 21);
            this.cmbAluno.TabIndex = 15;
            // 
            // btnMarcar
            // 
            this.btnMarcar.Location = new System.Drawing.Point(90, 220);
            this.btnMarcar.Name = "btnMarcar";
            this.btnMarcar.Size = new System.Drawing.Size(210, 30);
            this.btnMarcar.TabIndex = 16;
            this.btnMarcar.Text = "Marcar aula";
            this.btnMarcar.UseVisualStyleBackColor = true;
            this.btnMarcar.Click += new System.EventHandler(this.btnMarcar_Click);
            // 
            // grpAlunos
            // 
            this.grpAlunos.Controls.Add(this.dgvAlunosAula);
            this.grpAlunos.Controls.Add(this.lblOutroAluno);
            this.grpAlunos.Controls.Add(this.cmbOutroAluno);
            this.grpAlunos.Controls.Add(this.btnAdicionar);
            this.grpAlunos.Controls.Add(this.btnRemover);
            this.grpAlunos.Controls.Add(this.btnCancelar);
            this.grpAlunos.Location = new System.Drawing.Point(12, 302);
            this.grpAlunos.Name = "grpAlunos";
            this.grpAlunos.Size = new System.Drawing.Size(976, 306);
            this.grpAlunos.TabIndex = 17;
            this.grpAlunos.TabStop = false;
            this.grpAlunos.Text = "Alunos da aula selecionada";
            // 
            // dgvAlunosAula
            // 
            this.dgvAlunosAula.AllowUserToAddRows = false;
            this.dgvAlunosAula.AllowUserToDeleteRows = false;
            this.dgvAlunosAula.AllowUserToResizeRows = false;
            this.dgvAlunosAula.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAlunosAula.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAlunosAula.Location = new System.Drawing.Point(12, 22);
            this.dgvAlunosAula.MultiSelect = false;
            this.dgvAlunosAula.Name = "dgvAlunosAula";
            this.dgvAlunosAula.ReadOnly = true;
            this.dgvAlunosAula.RowHeadersVisible = false;
            this.dgvAlunosAula.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAlunosAula.Size = new System.Drawing.Size(638, 270);
            this.dgvAlunosAula.TabIndex = 18;
            // 
            // lblOutroAluno
            // 
            this.lblOutroAluno.AutoSize = true;
            this.lblOutroAluno.Location = new System.Drawing.Point(662, 26);
            this.lblOutroAluno.Name = "lblOutroAluno";
            this.lblOutroAluno.Size = new System.Drawing.Size(34, 13);
            this.lblOutroAluno.TabIndex = 19;
            this.lblOutroAluno.Text = "Aluno";
            // 
            // cmbOutroAluno
            // 
            this.cmbOutroAluno.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOutroAluno.FormattingEnabled = true;
            this.cmbOutroAluno.Location = new System.Drawing.Point(662, 44);
            this.cmbOutroAluno.Name = "cmbOutroAluno";
            this.cmbOutroAluno.Size = new System.Drawing.Size(300, 21);
            this.cmbOutroAluno.TabIndex = 20;
            // 
            // btnAdicionar
            // 
            this.btnAdicionar.Location = new System.Drawing.Point(662, 76);
            this.btnAdicionar.Name = "btnAdicionar";
            this.btnAdicionar.Size = new System.Drawing.Size(146, 30);
            this.btnAdicionar.TabIndex = 21;
            this.btnAdicionar.Text = "Adicionar à aula";
            this.btnAdicionar.UseVisualStyleBackColor = true;
            this.btnAdicionar.Click += new System.EventHandler(this.btnAdicionar_Click);
            // 
            // btnRemover
            // 
            this.btnRemover.Location = new System.Drawing.Point(816, 76);
            this.btnRemover.Name = "btnRemover";
            this.btnRemover.Size = new System.Drawing.Size(146, 30);
            this.btnRemover.TabIndex = 22;
            this.btnRemover.Text = "Retirar da aula";
            this.btnRemover.UseVisualStyleBackColor = true;
            this.btnRemover.Click += new System.EventHandler(this.btnRemover_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.Location = new System.Drawing.Point(662, 262);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(300, 30);
            this.btnCancelar.TabIndex = 23;
            this.btnCancelar.Text = "Cancelar a aula";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // FormAgendamentos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 620);
            this.Controls.Add(this.lblDia);
            this.Controls.Add(this.dtpDia);
            this.Controls.Add(this.dgvAulas);
            this.Controls.Add(this.grpMarcar);
            this.Controls.Add(this.grpAlunos);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormAgendamentos";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Agendamento de aulas";
            this.Load += new System.EventHandler(this.FormAgendamentos_Load);
            this.grpMarcar.ResumeLayout(false);
            this.grpMarcar.PerformLayout();
            this.grpAlunos.ResumeLayout(false);
            this.grpAlunos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAulas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAlunosAula)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblDia;
        private System.Windows.Forms.DateTimePicker dtpDia;
        private System.Windows.Forms.DataGridView dgvAulas;
        private System.Windows.Forms.GroupBox grpMarcar;
        private System.Windows.Forms.Label lblTipo;
        private System.Windows.Forms.ComboBox cmbTipo;
        private System.Windows.Forms.Label lblCategoria;
        private System.Windows.Forms.ComboBox cmbCategoria;
        private System.Windows.Forms.Label lblInstrutor;
        private System.Windows.Forms.ComboBox cmbInstrutor;
        private System.Windows.Forms.Label lblVeiculo;
        private System.Windows.Forms.ComboBox cmbVeiculo;
        private System.Windows.Forms.Label lblBloco;
        private System.Windows.Forms.ComboBox cmbBloco;
        private System.Windows.Forms.Label lblAluno;
        private System.Windows.Forms.ComboBox cmbAluno;
        private System.Windows.Forms.Button btnMarcar;
        private System.Windows.Forms.GroupBox grpAlunos;
        private System.Windows.Forms.DataGridView dgvAlunosAula;
        private System.Windows.Forms.Label lblOutroAluno;
        private System.Windows.Forms.ComboBox cmbOutroAluno;
        private System.Windows.Forms.Button btnAdicionar;
        private System.Windows.Forms.Button btnRemover;
        private System.Windows.Forms.Button btnCancelar;
    }
}
