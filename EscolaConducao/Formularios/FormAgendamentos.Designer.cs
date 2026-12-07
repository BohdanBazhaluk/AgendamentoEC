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
            this.btnSemanaAnterior = new System.Windows.Forms.Button();
            this.dtpDia = new System.Windows.Forms.DateTimePicker();
            this.btnSemanaSeguinte = new System.Windows.Forms.Button();
            this.lblSemana = new System.Windows.Forms.Label();
            this.dgvCalendario = new System.Windows.Forms.DataGridView();
            this.lblLegenda = new System.Windows.Forms.Label();
            this.grpMarcar = new System.Windows.Forms.GroupBox();
            this.lblBloco = new System.Windows.Forms.Label();
            this.lblTipo = new System.Windows.Forms.Label();
            this.cmbTipo = new System.Windows.Forms.ComboBox();
            this.lblCategoria = new System.Windows.Forms.Label();
            this.cmbCategoria = new System.Windows.Forms.ComboBox();
            this.lblInstrutor = new System.Windows.Forms.Label();
            this.cmbInstrutor = new System.Windows.Forms.ComboBox();
            this.lblVeiculo = new System.Windows.Forms.Label();
            this.cmbVeiculo = new System.Windows.Forms.ComboBox();
            this.lblAluno = new System.Windows.Forms.Label();
            this.cmbAluno = new System.Windows.Forms.ComboBox();
            this.btnMarcar = new System.Windows.Forms.Button();
            this.grpAulas = new System.Windows.Forms.GroupBox();
            this.lblDe = new System.Windows.Forms.Label();
            this.dtpDe = new System.Windows.Forms.DateTimePicker();
            this.lblAte = new System.Windows.Forms.Label();
            this.dtpAte = new System.Windows.Forms.DateTimePicker();
            this.lblFiltroInstrutor = new System.Windows.Forms.Label();
            this.cmbFiltroInstrutor = new System.Windows.Forms.ComboBox();
            this.lblFiltroCategoria = new System.Windows.Forms.Label();
            this.cmbFiltroCategoria = new System.Windows.Forms.ComboBox();
            this.dgvAulas = new System.Windows.Forms.DataGridView();
            this.lblFiltroEstado = new System.Windows.Forms.Label();
            this.cmbFiltroEstado = new System.Windows.Forms.ComboBox();
            this.dgvAlunosAula = new System.Windows.Forms.DataGridView();
            this.cmbOutroAluno = new System.Windows.Forms.ComboBox();
            this.btnAdicionar = new System.Windows.Forms.Button();
            this.btnRemover = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.grpMarcar.SuspendLayout();
            this.grpAulas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCalendario)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAulas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAlunosAula)).BeginInit();
            this.SuspendLayout();
            // 
            // btnSemanaAnterior
            // 
            this.btnSemanaAnterior.Location = new System.Drawing.Point(12, 10);
            this.btnSemanaAnterior.Name = "btnSemanaAnterior";
            this.btnSemanaAnterior.Size = new System.Drawing.Size(30, 24);
            this.btnSemanaAnterior.TabIndex = 0;
            this.btnSemanaAnterior.Text = "<";
            this.btnSemanaAnterior.UseVisualStyleBackColor = true;
            this.btnSemanaAnterior.Click += new System.EventHandler(this.btnSemanaAnterior_Click);
            // 
            // dtpDia
            // 
            this.dtpDia.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDia.Location = new System.Drawing.Point(48, 12);
            this.dtpDia.Name = "dtpDia";
            this.dtpDia.Size = new System.Drawing.Size(100, 20);
            this.dtpDia.TabIndex = 1;
            this.dtpDia.ValueChanged += new System.EventHandler(this.dtpDia_ValueChanged);
            // 
            // btnSemanaSeguinte
            // 
            this.btnSemanaSeguinte.Location = new System.Drawing.Point(154, 10);
            this.btnSemanaSeguinte.Name = "btnSemanaSeguinte";
            this.btnSemanaSeguinte.Size = new System.Drawing.Size(30, 24);
            this.btnSemanaSeguinte.TabIndex = 2;
            this.btnSemanaSeguinte.Text = ">";
            this.btnSemanaSeguinte.UseVisualStyleBackColor = true;
            this.btnSemanaSeguinte.Click += new System.EventHandler(this.btnSemanaSeguinte_Click);
            // 
            // lblSemana
            // 
            this.lblSemana.AutoSize = true;
            this.lblSemana.Location = new System.Drawing.Point(196, 16);
            this.lblSemana.Name = "lblSemana";
            this.lblSemana.Size = new System.Drawing.Size(39, 13);
            this.lblSemana.TabIndex = 3;
            this.lblSemana.Text = "Semana";
            // 
            // dgvCalendario
            // 
            this.dgvCalendario.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvCalendario.AllowUserToAddRows = false;
            this.dgvCalendario.AllowUserToDeleteRows = false;
            this.dgvCalendario.AllowUserToResizeRows = false;
            this.dgvCalendario.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCalendario.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCalendario.Location = new System.Drawing.Point(12, 42);
            this.dgvCalendario.MultiSelect = false;
            this.dgvCalendario.Name = "dgvCalendario";
            this.dgvCalendario.ReadOnly = true;
            this.dgvCalendario.RowHeadersVisible = false;
            this.dgvCalendario.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgvCalendario.Size = new System.Drawing.Size(712, 214);
            this.dgvCalendario.TabIndex = 4;
            this.dgvCalendario.SelectionChanged += new System.EventHandler(this.dgvCalendario_SelectionChanged);
            // 
            // lblLegenda
            // 
            this.lblLegenda.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblLegenda.AutoSize = true;
            this.lblLegenda.Location = new System.Drawing.Point(12, 260);
            this.lblLegenda.Name = "lblLegenda";
            this.lblLegenda.Size = new System.Drawing.Size(437, 13);
            this.lblLegenda.TabIndex = 5;
            this.lblLegenda.Text = "Verde: há instrutor livre.   Azul: aulas marcadas.   Cinzento: sem instrutor.";
            // 
            // grpMarcar
            // 
            this.grpMarcar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.grpMarcar.Controls.Add(this.lblBloco);
            this.grpMarcar.Controls.Add(this.lblTipo);
            this.grpMarcar.Controls.Add(this.cmbTipo);
            this.grpMarcar.Controls.Add(this.lblCategoria);
            this.grpMarcar.Controls.Add(this.cmbCategoria);
            this.grpMarcar.Controls.Add(this.lblInstrutor);
            this.grpMarcar.Controls.Add(this.cmbInstrutor);
            this.grpMarcar.Controls.Add(this.lblVeiculo);
            this.grpMarcar.Controls.Add(this.cmbVeiculo);
            this.grpMarcar.Controls.Add(this.lblAluno);
            this.grpMarcar.Controls.Add(this.cmbAluno);
            this.grpMarcar.Controls.Add(this.btnMarcar);
            this.grpMarcar.Location = new System.Drawing.Point(736, 12);
            this.grpMarcar.Name = "grpMarcar";
            this.grpMarcar.Size = new System.Drawing.Size(292, 262);
            this.grpMarcar.TabIndex = 6;
            this.grpMarcar.TabStop = false;
            this.grpMarcar.Text = "Marcar aula";
            // 
            // lblBloco
            // 
            this.lblBloco.AutoSize = true;
            this.lblBloco.Location = new System.Drawing.Point(12, 24);
            this.lblBloco.Name = "lblBloco";
            this.lblBloco.Size = new System.Drawing.Size(179, 13);
            this.lblBloco.TabIndex = 7;
            this.lblBloco.Text = "Escolha um bloco no calendário.";
            // 
            // lblTipo
            // 
            this.lblTipo.AutoSize = true;
            this.lblTipo.Location = new System.Drawing.Point(12, 55);
            this.lblTipo.Name = "lblTipo";
            this.lblTipo.Size = new System.Drawing.Size(28, 13);
            this.lblTipo.TabIndex = 8;
            this.lblTipo.Text = "Tipo";
            // 
            // cmbTipo
            // 
            this.cmbTipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipo.FormattingEnabled = true;
            this.cmbTipo.Location = new System.Drawing.Point(90, 52);
            this.cmbTipo.Name = "cmbTipo";
            this.cmbTipo.Size = new System.Drawing.Size(190, 21);
            this.cmbTipo.TabIndex = 9;
            this.cmbTipo.SelectedIndexChanged += new System.EventHandler(this.cmbTipo_SelectedIndexChanged);
            // 
            // lblCategoria
            // 
            this.lblCategoria.AutoSize = true;
            this.lblCategoria.Location = new System.Drawing.Point(12, 85);
            this.lblCategoria.Name = "lblCategoria";
            this.lblCategoria.Size = new System.Drawing.Size(56, 13);
            this.lblCategoria.TabIndex = 10;
            this.lblCategoria.Text = "Categoria";
            // 
            // cmbCategoria
            // 
            this.cmbCategoria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategoria.FormattingEnabled = true;
            this.cmbCategoria.Location = new System.Drawing.Point(90, 82);
            this.cmbCategoria.Name = "cmbCategoria";
            this.cmbCategoria.Size = new System.Drawing.Size(190, 21);
            this.cmbCategoria.TabIndex = 11;
            this.cmbCategoria.SelectedIndexChanged += new System.EventHandler(this.cmbCategoria_SelectedIndexChanged);
            // 
            // lblInstrutor
            // 
            this.lblInstrutor.AutoSize = true;
            this.lblInstrutor.Location = new System.Drawing.Point(12, 115);
            this.lblInstrutor.Name = "lblInstrutor";
            this.lblInstrutor.Size = new System.Drawing.Size(56, 13);
            this.lblInstrutor.TabIndex = 12;
            this.lblInstrutor.Text = "Instrutor";
            // 
            // cmbInstrutor
            // 
            this.cmbInstrutor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbInstrutor.FormattingEnabled = true;
            this.cmbInstrutor.Location = new System.Drawing.Point(90, 112);
            this.cmbInstrutor.Name = "cmbInstrutor";
            this.cmbInstrutor.Size = new System.Drawing.Size(190, 21);
            this.cmbInstrutor.TabIndex = 13;
            // 
            // lblVeiculo
            // 
            this.lblVeiculo.AutoSize = true;
            this.lblVeiculo.Location = new System.Drawing.Point(12, 145);
            this.lblVeiculo.Name = "lblVeiculo";
            this.lblVeiculo.Size = new System.Drawing.Size(45, 13);
            this.lblVeiculo.TabIndex = 14;
            this.lblVeiculo.Text = "Veículo";
            // 
            // cmbVeiculo
            // 
            this.cmbVeiculo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVeiculo.FormattingEnabled = true;
            this.cmbVeiculo.Location = new System.Drawing.Point(90, 142);
            this.cmbVeiculo.Name = "cmbVeiculo";
            this.cmbVeiculo.Size = new System.Drawing.Size(190, 21);
            this.cmbVeiculo.TabIndex = 15;
            // 
            // lblAluno
            // 
            this.lblAluno.AutoSize = true;
            this.lblAluno.Location = new System.Drawing.Point(12, 175);
            this.lblAluno.Name = "lblAluno";
            this.lblAluno.Size = new System.Drawing.Size(34, 13);
            this.lblAluno.TabIndex = 16;
            this.lblAluno.Text = "Aluno";
            // 
            // cmbAluno
            // 
            this.cmbAluno.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAluno.FormattingEnabled = true;
            this.cmbAluno.Location = new System.Drawing.Point(90, 172);
            this.cmbAluno.Name = "cmbAluno";
            this.cmbAluno.Size = new System.Drawing.Size(190, 21);
            this.cmbAluno.TabIndex = 17;
            // 
            // btnMarcar
            // 
            this.btnMarcar.Location = new System.Drawing.Point(90, 210);
            this.btnMarcar.Name = "btnMarcar";
            this.btnMarcar.Size = new System.Drawing.Size(190, 30);
            this.btnMarcar.TabIndex = 18;
            this.btnMarcar.Text = "Marcar aula";
            this.btnMarcar.UseVisualStyleBackColor = true;
            this.btnMarcar.Click += new System.EventHandler(this.btnMarcar_Click);
            // 
            // grpAulas
            // 
            this.grpAulas.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpAulas.Controls.Add(this.lblDe);
            this.grpAulas.Controls.Add(this.dtpDe);
            this.grpAulas.Controls.Add(this.lblAte);
            this.grpAulas.Controls.Add(this.dtpAte);
            this.grpAulas.Controls.Add(this.lblFiltroInstrutor);
            this.grpAulas.Controls.Add(this.cmbFiltroInstrutor);
            this.grpAulas.Controls.Add(this.lblFiltroCategoria);
            this.grpAulas.Controls.Add(this.cmbFiltroCategoria);
            this.grpAulas.Controls.Add(this.dgvAulas);
            this.grpAulas.Controls.Add(this.lblFiltroEstado);
            this.grpAulas.Controls.Add(this.cmbFiltroEstado);
            this.grpAulas.Controls.Add(this.dgvAlunosAula);
            this.grpAulas.Controls.Add(this.cmbOutroAluno);
            this.grpAulas.Controls.Add(this.btnAdicionar);
            this.grpAulas.Controls.Add(this.btnRemover);
            this.grpAulas.Controls.Add(this.btnCancelar);
            this.grpAulas.Location = new System.Drawing.Point(12, 284);
            this.grpAulas.Name = "grpAulas";
            this.grpAulas.Size = new System.Drawing.Size(1016, 284);
            this.grpAulas.TabIndex = 19;
            this.grpAulas.TabStop = false;
            this.grpAulas.Text = "Aulas marcadas";
            // 
            // lblDe
            // 
            this.lblDe.AutoSize = true;
            this.lblDe.Location = new System.Drawing.Point(12, 26);
            this.lblDe.Name = "lblDe";
            this.lblDe.Size = new System.Drawing.Size(17, 13);
            this.lblDe.TabIndex = 20;
            this.lblDe.Text = "De";
            // 
            // dtpDe
            // 
            this.dtpDe.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDe.Location = new System.Drawing.Point(35, 22);
            this.dtpDe.Name = "dtpDe";
            this.dtpDe.Size = new System.Drawing.Size(100, 20);
            this.dtpDe.TabIndex = 21;
            this.dtpDe.ValueChanged += new System.EventHandler(this.dtpDe_ValueChanged);
            // 
            // lblAte
            // 
            this.lblAte.AutoSize = true;
            this.lblAte.Location = new System.Drawing.Point(145, 26);
            this.lblAte.Name = "lblAte";
            this.lblAte.Size = new System.Drawing.Size(22, 13);
            this.lblAte.TabIndex = 22;
            this.lblAte.Text = "Até";
            // 
            // dtpAte
            // 
            this.dtpAte.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpAte.Location = new System.Drawing.Point(172, 22);
            this.dtpAte.Name = "dtpAte";
            this.dtpAte.Size = new System.Drawing.Size(100, 20);
            this.dtpAte.TabIndex = 23;
            this.dtpAte.ValueChanged += new System.EventHandler(this.dtpAte_ValueChanged);
            // 
            // lblFiltroInstrutor
            // 
            this.lblFiltroInstrutor.AutoSize = true;
            this.lblFiltroInstrutor.Location = new System.Drawing.Point(286, 26);
            this.lblFiltroInstrutor.Name = "lblFiltroInstrutor";
            this.lblFiltroInstrutor.Size = new System.Drawing.Size(56, 13);
            this.lblFiltroInstrutor.TabIndex = 24;
            this.lblFiltroInstrutor.Text = "Instrutor";
            // 
            // cmbFiltroInstrutor
            // 
            this.cmbFiltroInstrutor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFiltroInstrutor.FormattingEnabled = true;
            this.cmbFiltroInstrutor.Location = new System.Drawing.Point(338, 22);
            this.cmbFiltroInstrutor.Name = "cmbFiltroInstrutor";
            this.cmbFiltroInstrutor.Size = new System.Drawing.Size(130, 21);
            this.cmbFiltroInstrutor.TabIndex = 25;
            this.cmbFiltroInstrutor.SelectedIndexChanged += new System.EventHandler(this.cmbFiltroInstrutor_SelectedIndexChanged);
            // 
            // lblFiltroCategoria
            // 
            this.lblFiltroCategoria.AutoSize = true;
            this.lblFiltroCategoria.Location = new System.Drawing.Point(480, 26);
            this.lblFiltroCategoria.Name = "lblFiltroCategoria";
            this.lblFiltroCategoria.Size = new System.Drawing.Size(56, 13);
            this.lblFiltroCategoria.TabIndex = 26;
            this.lblFiltroCategoria.Text = "Categoria";
            // 
            // cmbFiltroCategoria
            // 
            this.cmbFiltroCategoria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFiltroCategoria.FormattingEnabled = true;
            this.cmbFiltroCategoria.Location = new System.Drawing.Point(536, 22);
            this.cmbFiltroCategoria.Name = "cmbFiltroCategoria";
            this.cmbFiltroCategoria.Size = new System.Drawing.Size(70, 21);
            this.cmbFiltroCategoria.TabIndex = 27;
            this.cmbFiltroCategoria.SelectedIndexChanged += new System.EventHandler(this.cmbFiltroCategoria_SelectedIndexChanged);
            // 
            // dgvAulas
            // 
            this.dgvAulas.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvAulas.AllowUserToAddRows = false;
            this.dgvAulas.AllowUserToDeleteRows = false;
            this.dgvAulas.AllowUserToResizeRows = false;
            this.dgvAulas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAulas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAulas.Location = new System.Drawing.Point(12, 52);
            this.dgvAulas.MultiSelect = false;
            this.dgvAulas.Name = "dgvAulas";
            this.dgvAulas.ReadOnly = true;
            this.dgvAulas.RowHeadersVisible = false;
            this.dgvAulas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAulas.Size = new System.Drawing.Size(600, 220);
            this.dgvAulas.TabIndex = 28;
            this.dgvAulas.SelectionChanged += new System.EventHandler(this.dgvAulas_SelectionChanged);
            // 
            // lblFiltroEstado
            // 
            this.lblFiltroEstado.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblFiltroEstado.AutoSize = true;
            this.lblFiltroEstado.Location = new System.Drawing.Point(624, 26);
            this.lblFiltroEstado.Name = "lblFiltroEstado";
            this.lblFiltroEstado.Size = new System.Drawing.Size(39, 13);
            this.lblFiltroEstado.TabIndex = 29;
            this.lblFiltroEstado.Text = "Estado";
            // 
            // cmbFiltroEstado
            // 
            this.cmbFiltroEstado.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbFiltroEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFiltroEstado.FormattingEnabled = true;
            this.cmbFiltroEstado.Location = new System.Drawing.Point(668, 22);
            this.cmbFiltroEstado.Name = "cmbFiltroEstado";
            this.cmbFiltroEstado.Size = new System.Drawing.Size(100, 21);
            this.cmbFiltroEstado.TabIndex = 30;
            this.cmbFiltroEstado.SelectedIndexChanged += new System.EventHandler(this.cmbFiltroEstado_SelectedIndexChanged);
            // 
            // dgvAlunosAula
            // 
            this.dgvAlunosAula.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvAlunosAula.AllowUserToAddRows = false;
            this.dgvAlunosAula.AllowUserToDeleteRows = false;
            this.dgvAlunosAula.AllowUserToResizeRows = false;
            this.dgvAlunosAula.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAlunosAula.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAlunosAula.Location = new System.Drawing.Point(624, 52);
            this.dgvAlunosAula.MultiSelect = false;
            this.dgvAlunosAula.Name = "dgvAlunosAula";
            this.dgvAlunosAula.ReadOnly = true;
            this.dgvAlunosAula.RowHeadersVisible = false;
            this.dgvAlunosAula.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAlunosAula.Size = new System.Drawing.Size(380, 124);
            this.dgvAlunosAula.TabIndex = 31;
            // 
            // cmbOutroAluno
            // 
            this.cmbOutroAluno.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbOutroAluno.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOutroAluno.FormattingEnabled = true;
            this.cmbOutroAluno.Location = new System.Drawing.Point(624, 184);
            this.cmbOutroAluno.Name = "cmbOutroAluno";
            this.cmbOutroAluno.Size = new System.Drawing.Size(380, 21);
            this.cmbOutroAluno.TabIndex = 32;
            // 
            // btnAdicionar
            // 
            this.btnAdicionar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAdicionar.Location = new System.Drawing.Point(624, 212);
            this.btnAdicionar.Name = "btnAdicionar";
            this.btnAdicionar.Size = new System.Drawing.Size(186, 28);
            this.btnAdicionar.TabIndex = 33;
            this.btnAdicionar.Text = "Juntar à aula";
            this.btnAdicionar.UseVisualStyleBackColor = true;
            this.btnAdicionar.Click += new System.EventHandler(this.btnAdicionar_Click);
            // 
            // btnRemover
            // 
            this.btnRemover.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRemover.Location = new System.Drawing.Point(818, 212);
            this.btnRemover.Name = "btnRemover";
            this.btnRemover.Size = new System.Drawing.Size(186, 28);
            this.btnRemover.TabIndex = 34;
            this.btnRemover.Text = "Retirar da aula";
            this.btnRemover.UseVisualStyleBackColor = true;
            this.btnRemover.Click += new System.EventHandler(this.btnRemover_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancelar.Location = new System.Drawing.Point(624, 244);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(380, 28);
            this.btnCancelar.TabIndex = 35;
            this.btnCancelar.Text = "Cancelar a aula";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // FormAgendamentos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1040, 580);
            this.Controls.Add(this.btnSemanaAnterior);
            this.Controls.Add(this.dtpDia);
            this.Controls.Add(this.btnSemanaSeguinte);
            this.Controls.Add(this.lblSemana);
            this.Controls.Add(this.dgvCalendario);
            this.Controls.Add(this.lblLegenda);
            this.Controls.Add(this.grpMarcar);
            this.Controls.Add(this.grpAulas);
            this.MinimumSize = new System.Drawing.Size(1056, 619);
            this.Name = "FormAgendamentos";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Agendamento de aulas";
            this.Load += new System.EventHandler(this.FormAgendamentos_Load);
            this.grpMarcar.ResumeLayout(false);
            this.grpMarcar.PerformLayout();
            this.grpAulas.ResumeLayout(false);
            this.grpAulas.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCalendario)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAulas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAlunosAula)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnSemanaAnterior;
        private System.Windows.Forms.DateTimePicker dtpDia;
        private System.Windows.Forms.Button btnSemanaSeguinte;
        private System.Windows.Forms.Label lblSemana;
        private System.Windows.Forms.DataGridView dgvCalendario;
        private System.Windows.Forms.Label lblLegenda;
        private System.Windows.Forms.GroupBox grpMarcar;
        private System.Windows.Forms.Label lblBloco;
        private System.Windows.Forms.Label lblTipo;
        private System.Windows.Forms.ComboBox cmbTipo;
        private System.Windows.Forms.Label lblCategoria;
        private System.Windows.Forms.ComboBox cmbCategoria;
        private System.Windows.Forms.Label lblInstrutor;
        private System.Windows.Forms.ComboBox cmbInstrutor;
        private System.Windows.Forms.Label lblVeiculo;
        private System.Windows.Forms.ComboBox cmbVeiculo;
        private System.Windows.Forms.Label lblAluno;
        private System.Windows.Forms.ComboBox cmbAluno;
        private System.Windows.Forms.Button btnMarcar;
        private System.Windows.Forms.GroupBox grpAulas;
        private System.Windows.Forms.Label lblDe;
        private System.Windows.Forms.DateTimePicker dtpDe;
        private System.Windows.Forms.Label lblAte;
        private System.Windows.Forms.DateTimePicker dtpAte;
        private System.Windows.Forms.Label lblFiltroInstrutor;
        private System.Windows.Forms.ComboBox cmbFiltroInstrutor;
        private System.Windows.Forms.Label lblFiltroCategoria;
        private System.Windows.Forms.ComboBox cmbFiltroCategoria;
        private System.Windows.Forms.DataGridView dgvAulas;
        private System.Windows.Forms.Label lblFiltroEstado;
        private System.Windows.Forms.ComboBox cmbFiltroEstado;
        private System.Windows.Forms.DataGridView dgvAlunosAula;
        private System.Windows.Forms.ComboBox cmbOutroAluno;
        private System.Windows.Forms.Button btnAdicionar;
        private System.Windows.Forms.Button btnRemover;
        private System.Windows.Forms.Button btnCancelar;
    }
}
