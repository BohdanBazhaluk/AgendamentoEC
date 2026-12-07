namespace EscolaConducao.Formularios
{
    partial class FormCliente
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
            this.lblBoasVindas = new System.Windows.Forms.Label();
            this.btnSair = new System.Windows.Forms.Button();
            this.lblInscricao = new System.Windows.Forms.Label();
            this.cmbInscricao = new System.Windows.Forms.ComboBox();
            this.lblResumo = new System.Windows.Forms.Label();
            this.tabs = new System.Windows.Forms.TabControl();
            this.tabAulas = new System.Windows.Forms.TabPage();
            this.btnSemanaAnterior = new System.Windows.Forms.Button();
            this.dtpDia = new System.Windows.Forms.DateTimePicker();
            this.btnSemanaSeguinte = new System.Windows.Forms.Button();
            this.lblSemana = new System.Windows.Forms.Label();
            this.lblLegenda = new System.Windows.Forms.Label();
            this.dgvCalendario = new System.Windows.Forms.DataGridView();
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
            this.btnMarcar = new System.Windows.Forms.Button();
            this.btnDesmarcar = new System.Windows.Forms.Button();
            this.tabPagamentos = new System.Windows.Forms.TabPage();
            this.dgvPagamentos = new System.Windows.Forms.DataGridView();
            this.tabExames = new System.Windows.Forms.TabPage();
            this.dgvExames = new System.Windows.Forms.DataGridView();
            this.tabs.SuspendLayout();
            this.tabAulas.SuspendLayout();
            this.grpMarcar.SuspendLayout();
            this.tabPagamentos.SuspendLayout();
            this.tabExames.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCalendario)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPagamentos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvExames)).BeginInit();
            this.SuspendLayout();
            // 
            // lblBoasVindas
            // 
            this.lblBoasVindas.AutoSize = true;
            this.lblBoasVindas.Location = new System.Drawing.Point(12, 12);
            this.lblBoasVindas.Name = "lblBoasVindas";
            this.lblBoasVindas.Size = new System.Drawing.Size(190, 24);
            this.lblBoasVindas.TabIndex = 0;
            this.lblBoasVindas.Text = "Olá";
            // 
            // btnSair
            // 
            this.btnSair.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSair.Location = new System.Drawing.Point(908, 10);
            this.btnSair.Name = "btnSair";
            this.btnSair.Size = new System.Drawing.Size(120, 28);
            this.btnSair.TabIndex = 1;
            this.btnSair.Text = "Terminar sessão";
            this.btnSair.UseVisualStyleBackColor = true;
            this.btnSair.Click += new System.EventHandler(this.btnSair_Click);
            // 
            // lblInscricao
            // 
            this.lblInscricao.AutoSize = true;
            this.lblInscricao.Location = new System.Drawing.Point(12, 54);
            this.lblInscricao.Name = "lblInscricao";
            this.lblInscricao.Size = new System.Drawing.Size(56, 13);
            this.lblInscricao.TabIndex = 2;
            this.lblInscricao.Text = "Inscrição";
            // 
            // cmbInscricao
            // 
            this.cmbInscricao.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbInscricao.FormattingEnabled = true;
            this.cmbInscricao.Location = new System.Drawing.Point(70, 50);
            this.cmbInscricao.Name = "cmbInscricao";
            this.cmbInscricao.Size = new System.Drawing.Size(260, 21);
            this.cmbInscricao.TabIndex = 3;
            this.cmbInscricao.SelectedIndexChanged += new System.EventHandler(this.cmbInscricao_SelectedIndexChanged);
            // 
            // lblResumo
            // 
            this.lblResumo.AutoSize = true;
            this.lblResumo.Location = new System.Drawing.Point(345, 54);
            this.lblResumo.Name = "lblResumo";
            this.lblResumo.Size = new System.Drawing.Size(129, 13);
            this.lblResumo.TabIndex = 4;
            this.lblResumo.Text = "Escolha uma inscrição.";
            // 
            // tabs
            // 
            this.tabs.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.tabs.Controls.Add(this.tabAulas);
            this.tabs.Controls.Add(this.tabPagamentos);
            this.tabs.Controls.Add(this.tabExames);
            this.tabs.Location = new System.Drawing.Point(12, 82);
            this.tabs.Name = "tabs";
            this.tabs.SelectedIndex = 0;
            this.tabs.Size = new System.Drawing.Size(1016, 486);
            this.tabs.TabIndex = 5;
            // 
            // tabAulas
            // 
            this.tabAulas.Controls.Add(this.btnSemanaAnterior);
            this.tabAulas.Controls.Add(this.dtpDia);
            this.tabAulas.Controls.Add(this.btnSemanaSeguinte);
            this.tabAulas.Controls.Add(this.lblSemana);
            this.tabAulas.Controls.Add(this.lblLegenda);
            this.tabAulas.Controls.Add(this.dgvCalendario);
            this.tabAulas.Controls.Add(this.grpMarcar);
            this.tabAulas.Controls.Add(this.btnDesmarcar);
            this.tabAulas.Location = new System.Drawing.Point(4, 22);
            this.tabAulas.Name = "tabAulas";
            this.tabAulas.Padding = new System.Windows.Forms.Padding(3);
            this.tabAulas.Size = new System.Drawing.Size(1008, 460);
            this.tabAulas.TabIndex = 6;
            this.tabAulas.Text = "As minhas aulas";
            this.tabAulas.UseVisualStyleBackColor = true;
            // 
            // btnSemanaAnterior
            // 
            this.btnSemanaAnterior.Location = new System.Drawing.Point(6, 8);
            this.btnSemanaAnterior.Name = "btnSemanaAnterior";
            this.btnSemanaAnterior.Size = new System.Drawing.Size(30, 24);
            this.btnSemanaAnterior.TabIndex = 7;
            this.btnSemanaAnterior.Text = "<";
            this.btnSemanaAnterior.UseVisualStyleBackColor = true;
            this.btnSemanaAnterior.Click += new System.EventHandler(this.btnSemanaAnterior_Click);
            // 
            // dtpDia
            // 
            this.dtpDia.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDia.Location = new System.Drawing.Point(42, 10);
            this.dtpDia.Name = "dtpDia";
            this.dtpDia.Size = new System.Drawing.Size(100, 20);
            this.dtpDia.TabIndex = 8;
            this.dtpDia.ValueChanged += new System.EventHandler(this.dtpDia_ValueChanged);
            // 
            // btnSemanaSeguinte
            // 
            this.btnSemanaSeguinte.Location = new System.Drawing.Point(148, 8);
            this.btnSemanaSeguinte.Name = "btnSemanaSeguinte";
            this.btnSemanaSeguinte.Size = new System.Drawing.Size(30, 24);
            this.btnSemanaSeguinte.TabIndex = 9;
            this.btnSemanaSeguinte.Text = ">";
            this.btnSemanaSeguinte.UseVisualStyleBackColor = true;
            this.btnSemanaSeguinte.Click += new System.EventHandler(this.btnSemanaSeguinte_Click);
            // 
            // lblSemana
            // 
            this.lblSemana.AutoSize = true;
            this.lblSemana.Location = new System.Drawing.Point(190, 14);
            this.lblSemana.Name = "lblSemana";
            this.lblSemana.Size = new System.Drawing.Size(39, 13);
            this.lblSemana.TabIndex = 10;
            this.lblSemana.Text = "Semana";
            // 
            // lblLegenda
            // 
            this.lblLegenda.AutoSize = true;
            this.lblLegenda.Location = new System.Drawing.Point(360, 14);
            this.lblLegenda.Name = "lblLegenda";
            this.lblLegenda.Size = new System.Drawing.Size(235, 13);
            this.lblLegenda.TabIndex = 11;
            this.lblLegenda.Text = "Verde: bloco livre.   Azul: a minha aula.";
            // 
            // dgvCalendario
            // 
            this.dgvCalendario.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvCalendario.AllowUserToAddRows = false;
            this.dgvCalendario.AllowUserToDeleteRows = false;
            this.dgvCalendario.AllowUserToResizeRows = false;
            this.dgvCalendario.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCalendario.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCalendario.Location = new System.Drawing.Point(6, 40);
            this.dgvCalendario.MultiSelect = false;
            this.dgvCalendario.Name = "dgvCalendario";
            this.dgvCalendario.ReadOnly = true;
            this.dgvCalendario.RowHeadersVisible = false;
            this.dgvCalendario.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgvCalendario.Size = new System.Drawing.Size(690, 414);
            this.dgvCalendario.TabIndex = 12;
            this.dgvCalendario.SelectionChanged += new System.EventHandler(this.dgvCalendario_SelectionChanged);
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
            this.grpMarcar.Controls.Add(this.btnMarcar);
            this.grpMarcar.Location = new System.Drawing.Point(708, 34);
            this.grpMarcar.Name = "grpMarcar";
            this.grpMarcar.Size = new System.Drawing.Size(294, 222);
            this.grpMarcar.TabIndex = 13;
            this.grpMarcar.TabStop = false;
            this.grpMarcar.Text = "Marcar aula";
            // 
            // lblBloco
            // 
            this.lblBloco.AutoSize = true;
            this.lblBloco.Location = new System.Drawing.Point(12, 24);
            this.lblBloco.Name = "lblBloco";
            this.lblBloco.Size = new System.Drawing.Size(179, 13);
            this.lblBloco.TabIndex = 14;
            this.lblBloco.Text = "Escolha um bloco no calendário.";
            // 
            // lblTipo
            // 
            this.lblTipo.AutoSize = true;
            this.lblTipo.Location = new System.Drawing.Point(12, 55);
            this.lblTipo.Name = "lblTipo";
            this.lblTipo.Size = new System.Drawing.Size(28, 13);
            this.lblTipo.TabIndex = 15;
            this.lblTipo.Text = "Tipo";
            // 
            // cmbTipo
            // 
            this.cmbTipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipo.FormattingEnabled = true;
            this.cmbTipo.Location = new System.Drawing.Point(90, 52);
            this.cmbTipo.Name = "cmbTipo";
            this.cmbTipo.Size = new System.Drawing.Size(190, 21);
            this.cmbTipo.TabIndex = 16;
            this.cmbTipo.SelectedIndexChanged += new System.EventHandler(this.cmbTipo_SelectedIndexChanged);
            // 
            // lblCategoria
            // 
            this.lblCategoria.AutoSize = true;
            this.lblCategoria.Location = new System.Drawing.Point(12, 85);
            this.lblCategoria.Name = "lblCategoria";
            this.lblCategoria.Size = new System.Drawing.Size(56, 13);
            this.lblCategoria.TabIndex = 17;
            this.lblCategoria.Text = "Categoria";
            // 
            // cmbCategoria
            // 
            this.cmbCategoria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategoria.FormattingEnabled = true;
            this.cmbCategoria.Location = new System.Drawing.Point(90, 82);
            this.cmbCategoria.Name = "cmbCategoria";
            this.cmbCategoria.Size = new System.Drawing.Size(190, 21);
            this.cmbCategoria.TabIndex = 18;
            this.cmbCategoria.SelectedIndexChanged += new System.EventHandler(this.cmbCategoria_SelectedIndexChanged);
            // 
            // lblInstrutor
            // 
            this.lblInstrutor.AutoSize = true;
            this.lblInstrutor.Location = new System.Drawing.Point(12, 115);
            this.lblInstrutor.Name = "lblInstrutor";
            this.lblInstrutor.Size = new System.Drawing.Size(56, 13);
            this.lblInstrutor.TabIndex = 19;
            this.lblInstrutor.Text = "Instrutor";
            // 
            // cmbInstrutor
            // 
            this.cmbInstrutor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbInstrutor.FormattingEnabled = true;
            this.cmbInstrutor.Location = new System.Drawing.Point(90, 112);
            this.cmbInstrutor.Name = "cmbInstrutor";
            this.cmbInstrutor.Size = new System.Drawing.Size(190, 21);
            this.cmbInstrutor.TabIndex = 20;
            // 
            // lblVeiculo
            // 
            this.lblVeiculo.AutoSize = true;
            this.lblVeiculo.Location = new System.Drawing.Point(12, 145);
            this.lblVeiculo.Name = "lblVeiculo";
            this.lblVeiculo.Size = new System.Drawing.Size(45, 13);
            this.lblVeiculo.TabIndex = 21;
            this.lblVeiculo.Text = "Veículo";
            // 
            // cmbVeiculo
            // 
            this.cmbVeiculo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVeiculo.FormattingEnabled = true;
            this.cmbVeiculo.Location = new System.Drawing.Point(90, 142);
            this.cmbVeiculo.Name = "cmbVeiculo";
            this.cmbVeiculo.Size = new System.Drawing.Size(190, 21);
            this.cmbVeiculo.TabIndex = 22;
            // 
            // btnMarcar
            // 
            this.btnMarcar.Location = new System.Drawing.Point(90, 180);
            this.btnMarcar.Name = "btnMarcar";
            this.btnMarcar.Size = new System.Drawing.Size(190, 30);
            this.btnMarcar.TabIndex = 23;
            this.btnMarcar.Text = "Marcar aula";
            this.btnMarcar.UseVisualStyleBackColor = true;
            this.btnMarcar.Click += new System.EventHandler(this.btnMarcar_Click);
            // 
            // btnDesmarcar
            // 
            this.btnDesmarcar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDesmarcar.Location = new System.Drawing.Point(708, 266);
            this.btnDesmarcar.Name = "btnDesmarcar";
            this.btnDesmarcar.Size = new System.Drawing.Size(294, 30);
            this.btnDesmarcar.TabIndex = 24;
            this.btnDesmarcar.Text = "Desmarcar a aula selecionada";
            this.btnDesmarcar.UseVisualStyleBackColor = true;
            this.btnDesmarcar.Click += new System.EventHandler(this.btnDesmarcar_Click);
            // 
            // tabPagamentos
            // 
            this.tabPagamentos.Controls.Add(this.dgvPagamentos);
            this.tabPagamentos.Location = new System.Drawing.Point(4, 22);
            this.tabPagamentos.Name = "tabPagamentos";
            this.tabPagamentos.Padding = new System.Windows.Forms.Padding(3);
            this.tabPagamentos.Size = new System.Drawing.Size(1008, 460);
            this.tabPagamentos.TabIndex = 25;
            this.tabPagamentos.Text = "Pagamentos";
            this.tabPagamentos.UseVisualStyleBackColor = true;
            // 
            // dgvPagamentos
            // 
            this.dgvPagamentos.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvPagamentos.AllowUserToAddRows = false;
            this.dgvPagamentos.AllowUserToDeleteRows = false;
            this.dgvPagamentos.AllowUserToResizeRows = false;
            this.dgvPagamentos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPagamentos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPagamentos.Location = new System.Drawing.Point(6, 6);
            this.dgvPagamentos.MultiSelect = false;
            this.dgvPagamentos.Name = "dgvPagamentos";
            this.dgvPagamentos.ReadOnly = true;
            this.dgvPagamentos.RowHeadersVisible = false;
            this.dgvPagamentos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPagamentos.Size = new System.Drawing.Size(996, 448);
            this.dgvPagamentos.TabIndex = 26;
            // 
            // tabExames
            // 
            this.tabExames.Controls.Add(this.dgvExames);
            this.tabExames.Location = new System.Drawing.Point(4, 22);
            this.tabExames.Name = "tabExames";
            this.tabExames.Padding = new System.Windows.Forms.Padding(3);
            this.tabExames.Size = new System.Drawing.Size(1008, 460);
            this.tabExames.TabIndex = 27;
            this.tabExames.Text = "Exames";
            this.tabExames.UseVisualStyleBackColor = true;
            // 
            // dgvExames
            // 
            this.dgvExames.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvExames.AllowUserToAddRows = false;
            this.dgvExames.AllowUserToDeleteRows = false;
            this.dgvExames.AllowUserToResizeRows = false;
            this.dgvExames.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvExames.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvExames.Location = new System.Drawing.Point(6, 6);
            this.dgvExames.MultiSelect = false;
            this.dgvExames.Name = "dgvExames";
            this.dgvExames.ReadOnly = true;
            this.dgvExames.RowHeadersVisible = false;
            this.dgvExames.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvExames.Size = new System.Drawing.Size(996, 448);
            this.dgvExames.TabIndex = 28;
            // 
            // FormCliente
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1040, 580);
            this.Controls.Add(this.lblBoasVindas);
            this.Controls.Add(this.btnSair);
            this.Controls.Add(this.lblInscricao);
            this.Controls.Add(this.cmbInscricao);
            this.Controls.Add(this.lblResumo);
            this.Controls.Add(this.tabs);
            this.MinimumSize = new System.Drawing.Size(1056, 619);
            this.Name = "FormCliente";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Escola de Condução - A minha área";
            this.Load += new System.EventHandler(this.FormCliente_Load);
            this.tabs.ResumeLayout(false);
            this.tabAulas.ResumeLayout(false);
            this.tabAulas.PerformLayout();
            this.grpMarcar.ResumeLayout(false);
            this.grpMarcar.PerformLayout();
            this.tabPagamentos.ResumeLayout(false);
            this.tabPagamentos.PerformLayout();
            this.tabExames.ResumeLayout(false);
            this.tabExames.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCalendario)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPagamentos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvExames)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblBoasVindas;
        private System.Windows.Forms.Button btnSair;
        private System.Windows.Forms.Label lblInscricao;
        private System.Windows.Forms.ComboBox cmbInscricao;
        private System.Windows.Forms.Label lblResumo;
        private System.Windows.Forms.TabControl tabs;
        private System.Windows.Forms.TabPage tabAulas;
        private System.Windows.Forms.Button btnSemanaAnterior;
        private System.Windows.Forms.DateTimePicker dtpDia;
        private System.Windows.Forms.Button btnSemanaSeguinte;
        private System.Windows.Forms.Label lblSemana;
        private System.Windows.Forms.Label lblLegenda;
        private System.Windows.Forms.DataGridView dgvCalendario;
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
        private System.Windows.Forms.Button btnMarcar;
        private System.Windows.Forms.Button btnDesmarcar;
        private System.Windows.Forms.TabPage tabPagamentos;
        private System.Windows.Forms.DataGridView dgvPagamentos;
        private System.Windows.Forms.TabPage tabExames;
        private System.Windows.Forms.DataGridView dgvExames;
    }
}
