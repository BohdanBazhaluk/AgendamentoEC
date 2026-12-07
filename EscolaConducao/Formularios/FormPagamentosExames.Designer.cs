namespace EscolaConducao.Formularios
{
    partial class FormPagamentosExames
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
            this.lblPesquisa = new System.Windows.Forms.Label();
            this.txtPesquisa = new System.Windows.Forms.TextBox();
            this.lblFiltroEstado = new System.Windows.Forms.Label();
            this.cmbFiltroEstado = new System.Windows.Forms.ComboBox();
            this.lblInscricao = new System.Windows.Forms.Label();
            this.cmbInscricao = new System.Windows.Forms.ComboBox();
            this.lblResumo = new System.Windows.Forms.Label();
            this.tabs = new System.Windows.Forms.TabControl();
            this.tabPagamentos = new System.Windows.Forms.TabPage();
            this.lblFiltroPagamento = new System.Windows.Forms.Label();
            this.cmbFiltroPagamento = new System.Windows.Forms.ComboBox();
            this.dgvPagamentos = new System.Windows.Forms.DataGridView();
            this.lblValor = new System.Windows.Forms.Label();
            this.numValor = new System.Windows.Forms.NumericUpDown();
            this.lblMetodo = new System.Windows.Forms.Label();
            this.cmbMetodo = new System.Windows.Forms.ComboBox();
            this.lblEstado = new System.Windows.Forms.Label();
            this.cmbEstado = new System.Windows.Forms.ComboBox();
            this.btnRegistarPagamento = new System.Windows.Forms.Button();
            this.btnMarcarPago = new System.Windows.Forms.Button();
            this.btnAnular = new System.Windows.Forms.Button();
            this.tabExames = new System.Windows.Forms.TabPage();
            this.lblFiltroResultado = new System.Windows.Forms.Label();
            this.cmbFiltroResultado = new System.Windows.Forms.ComboBox();
            this.dgvExames = new System.Windows.Forms.DataGridView();
            this.lblCategoria = new System.Windows.Forms.Label();
            this.cmbCategoria = new System.Windows.Forms.ComboBox();
            this.lblTipo = new System.Windows.Forms.Label();
            this.cmbTipo = new System.Windows.Forms.ComboBox();
            this.lblDataExame = new System.Windows.Forms.Label();
            this.dtpExame = new System.Windows.Forms.DateTimePicker();
            this.lblCentro = new System.Windows.Forms.Label();
            this.txtCentro = new System.Windows.Forms.TextBox();
            this.chkTaxaPaga = new System.Windows.Forms.CheckBox();
            this.btnMarcarExame = new System.Windows.Forms.Button();
            this.lblResultado = new System.Windows.Forms.Label();
            this.cmbResultado = new System.Windows.Forms.ComboBox();
            this.btnGuardarResultado = new System.Windows.Forms.Button();
            this.btnTaxaPaga = new System.Windows.Forms.Button();
            this.tabs.SuspendLayout();
            this.tabPagamentos.SuspendLayout();
            this.tabExames.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPagamentos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numValor)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvExames)).BeginInit();
            this.SuspendLayout();
            // 
            // lblPesquisa
            // 
            this.lblPesquisa.AutoSize = true;
            this.lblPesquisa.Location = new System.Drawing.Point(12, 16);
            this.lblPesquisa.Name = "lblPesquisa";
            this.lblPesquisa.Size = new System.Drawing.Size(56, 13);
            this.lblPesquisa.TabIndex = 0;
            this.lblPesquisa.Text = "Pesquisar";
            // 
            // txtPesquisa
            // 
            this.txtPesquisa.Location = new System.Drawing.Point(75, 12);
            this.txtPesquisa.Name = "txtPesquisa";
            this.txtPesquisa.Size = new System.Drawing.Size(170, 20);
            this.txtPesquisa.TabIndex = 1;
            this.txtPesquisa.TextChanged += new System.EventHandler(this.txtPesquisa_TextChanged);
            // 
            // lblFiltroEstado
            // 
            this.lblFiltroEstado.AutoSize = true;
            this.lblFiltroEstado.Location = new System.Drawing.Point(258, 16);
            this.lblFiltroEstado.Name = "lblFiltroEstado";
            this.lblFiltroEstado.Size = new System.Drawing.Size(39, 13);
            this.lblFiltroEstado.TabIndex = 2;
            this.lblFiltroEstado.Text = "Estado";
            // 
            // cmbFiltroEstado
            // 
            this.cmbFiltroEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFiltroEstado.FormattingEnabled = true;
            this.cmbFiltroEstado.Location = new System.Drawing.Point(302, 12);
            this.cmbFiltroEstado.Name = "cmbFiltroEstado";
            this.cmbFiltroEstado.Size = new System.Drawing.Size(100, 21);
            this.cmbFiltroEstado.TabIndex = 3;
            this.cmbFiltroEstado.SelectedIndexChanged += new System.EventHandler(this.cmbFiltroEstado_SelectedIndexChanged);
            // 
            // lblInscricao
            // 
            this.lblInscricao.AutoSize = true;
            this.lblInscricao.Location = new System.Drawing.Point(418, 16);
            this.lblInscricao.Name = "lblInscricao";
            this.lblInscricao.Size = new System.Drawing.Size(56, 13);
            this.lblInscricao.TabIndex = 4;
            this.lblInscricao.Text = "Inscrição";
            // 
            // cmbInscricao
            // 
            this.cmbInscricao.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbInscricao.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbInscricao.FormattingEnabled = true;
            this.cmbInscricao.Location = new System.Drawing.Point(474, 12);
            this.cmbInscricao.Name = "cmbInscricao";
            this.cmbInscricao.Size = new System.Drawing.Size(414, 21);
            this.cmbInscricao.TabIndex = 5;
            this.cmbInscricao.SelectedIndexChanged += new System.EventHandler(this.cmbInscricao_SelectedIndexChanged);
            // 
            // lblResumo
            // 
            this.lblResumo.AutoSize = true;
            this.lblResumo.Location = new System.Drawing.Point(12, 46);
            this.lblResumo.Name = "lblResumo";
            this.lblResumo.Size = new System.Drawing.Size(129, 13);
            this.lblResumo.TabIndex = 6;
            this.lblResumo.Text = "Escolha uma inscrição.";
            // 
            // tabs
            // 
            this.tabs.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.tabs.Controls.Add(this.tabPagamentos);
            this.tabs.Controls.Add(this.tabExames);
            this.tabs.Location = new System.Drawing.Point(12, 70);
            this.tabs.Name = "tabs";
            this.tabs.SelectedIndex = 0;
            this.tabs.Size = new System.Drawing.Size(876, 518);
            this.tabs.TabIndex = 7;
            // 
            // tabPagamentos
            // 
            this.tabPagamentos.Controls.Add(this.lblFiltroPagamento);
            this.tabPagamentos.Controls.Add(this.cmbFiltroPagamento);
            this.tabPagamentos.Controls.Add(this.dgvPagamentos);
            this.tabPagamentos.Controls.Add(this.lblValor);
            this.tabPagamentos.Controls.Add(this.numValor);
            this.tabPagamentos.Controls.Add(this.lblMetodo);
            this.tabPagamentos.Controls.Add(this.cmbMetodo);
            this.tabPagamentos.Controls.Add(this.lblEstado);
            this.tabPagamentos.Controls.Add(this.cmbEstado);
            this.tabPagamentos.Controls.Add(this.btnRegistarPagamento);
            this.tabPagamentos.Controls.Add(this.btnMarcarPago);
            this.tabPagamentos.Controls.Add(this.btnAnular);
            this.tabPagamentos.Location = new System.Drawing.Point(4, 22);
            this.tabPagamentos.Name = "tabPagamentos";
            this.tabPagamentos.Padding = new System.Windows.Forms.Padding(3);
            this.tabPagamentos.Size = new System.Drawing.Size(868, 492);
            this.tabPagamentos.TabIndex = 8;
            this.tabPagamentos.Text = "Pagamentos";
            this.tabPagamentos.UseVisualStyleBackColor = true;
            // 
            // lblFiltroPagamento
            // 
            this.lblFiltroPagamento.AutoSize = true;
            this.lblFiltroPagamento.Location = new System.Drawing.Point(6, 10);
            this.lblFiltroPagamento.Name = "lblFiltroPagamento";
            this.lblFiltroPagamento.Size = new System.Drawing.Size(45, 13);
            this.lblFiltroPagamento.TabIndex = 9;
            this.lblFiltroPagamento.Text = "Mostrar";
            // 
            // cmbFiltroPagamento
            // 
            this.cmbFiltroPagamento.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFiltroPagamento.FormattingEnabled = true;
            this.cmbFiltroPagamento.Location = new System.Drawing.Point(56, 6);
            this.cmbFiltroPagamento.Name = "cmbFiltroPagamento";
            this.cmbFiltroPagamento.Size = new System.Drawing.Size(110, 21);
            this.cmbFiltroPagamento.TabIndex = 10;
            this.cmbFiltroPagamento.SelectedIndexChanged += new System.EventHandler(this.cmbFiltroPagamento_SelectedIndexChanged);
            // 
            // dgvPagamentos
            // 
            this.dgvPagamentos.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvPagamentos.AllowUserToAddRows = false;
            this.dgvPagamentos.AllowUserToDeleteRows = false;
            this.dgvPagamentos.AllowUserToResizeRows = false;
            this.dgvPagamentos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPagamentos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPagamentos.Location = new System.Drawing.Point(6, 34);
            this.dgvPagamentos.MultiSelect = false;
            this.dgvPagamentos.Name = "dgvPagamentos";
            this.dgvPagamentos.ReadOnly = true;
            this.dgvPagamentos.RowHeadersVisible = false;
            this.dgvPagamentos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPagamentos.Size = new System.Drawing.Size(856, 272);
            this.dgvPagamentos.TabIndex = 11;
            // 
            // lblValor
            // 
            this.lblValor.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblValor.AutoSize = true;
            this.lblValor.Location = new System.Drawing.Point(6, 324);
            this.lblValor.Name = "lblValor";
            this.lblValor.Size = new System.Drawing.Size(56, 13);
            this.lblValor.TabIndex = 12;
            this.lblValor.Text = "Valor (€)";
            // 
            // numValor
            // 
            this.numValor.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.numValor.DecimalPlaces = 2;
            this.numValor.Location = new System.Drawing.Point(70, 322);
            this.numValor.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.numValor.Name = "numValor";
            this.numValor.Size = new System.Drawing.Size(90, 20);
            this.numValor.TabIndex = 13;
            // 
            // lblMetodo
            // 
            this.lblMetodo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblMetodo.AutoSize = true;
            this.lblMetodo.Location = new System.Drawing.Point(180, 324);
            this.lblMetodo.Name = "lblMetodo";
            this.lblMetodo.Size = new System.Drawing.Size(39, 13);
            this.lblMetodo.TabIndex = 14;
            this.lblMetodo.Text = "Método";
            // 
            // cmbMetodo
            // 
            this.cmbMetodo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.cmbMetodo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMetodo.FormattingEnabled = true;
            this.cmbMetodo.Location = new System.Drawing.Point(235, 321);
            this.cmbMetodo.Name = "cmbMetodo";
            this.cmbMetodo.Size = new System.Drawing.Size(130, 21);
            this.cmbMetodo.TabIndex = 15;
            // 
            // lblEstado
            // 
            this.lblEstado.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblEstado.AutoSize = true;
            this.lblEstado.Location = new System.Drawing.Point(385, 324);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(39, 13);
            this.lblEstado.TabIndex = 16;
            this.lblEstado.Text = "Estado";
            // 
            // cmbEstado
            // 
            this.cmbEstado.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.cmbEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEstado.FormattingEnabled = true;
            this.cmbEstado.Location = new System.Drawing.Point(435, 321);
            this.cmbEstado.Name = "cmbEstado";
            this.cmbEstado.Size = new System.Drawing.Size(100, 21);
            this.cmbEstado.TabIndex = 17;
            // 
            // btnRegistarPagamento
            // 
            this.btnRegistarPagamento.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnRegistarPagamento.Location = new System.Drawing.Point(555, 317);
            this.btnRegistarPagamento.Name = "btnRegistarPagamento";
            this.btnRegistarPagamento.Size = new System.Drawing.Size(150, 30);
            this.btnRegistarPagamento.TabIndex = 18;
            this.btnRegistarPagamento.Text = "Registar pagamento";
            this.btnRegistarPagamento.UseVisualStyleBackColor = true;
            this.btnRegistarPagamento.Click += new System.EventHandler(this.btnRegistarPagamento_Click);
            // 
            // btnMarcarPago
            // 
            this.btnMarcarPago.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnMarcarPago.Location = new System.Drawing.Point(6, 362);
            this.btnMarcarPago.Name = "btnMarcarPago";
            this.btnMarcarPago.Size = new System.Drawing.Size(220, 30);
            this.btnMarcarPago.TabIndex = 19;
            this.btnMarcarPago.Text = "Marcar o selecionado como pago";
            this.btnMarcarPago.UseVisualStyleBackColor = true;
            this.btnMarcarPago.Click += new System.EventHandler(this.btnMarcarPago_Click);
            // 
            // btnAnular
            // 
            this.btnAnular.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnAnular.Location = new System.Drawing.Point(236, 362);
            this.btnAnular.Name = "btnAnular";
            this.btnAnular.Size = new System.Drawing.Size(220, 30);
            this.btnAnular.TabIndex = 20;
            this.btnAnular.Text = "Anular o selecionado";
            this.btnAnular.UseVisualStyleBackColor = true;
            this.btnAnular.Click += new System.EventHandler(this.btnAnular_Click);
            // 
            // tabExames
            // 
            this.tabExames.Controls.Add(this.lblFiltroResultado);
            this.tabExames.Controls.Add(this.cmbFiltroResultado);
            this.tabExames.Controls.Add(this.dgvExames);
            this.tabExames.Controls.Add(this.lblCategoria);
            this.tabExames.Controls.Add(this.cmbCategoria);
            this.tabExames.Controls.Add(this.lblTipo);
            this.tabExames.Controls.Add(this.cmbTipo);
            this.tabExames.Controls.Add(this.lblDataExame);
            this.tabExames.Controls.Add(this.dtpExame);
            this.tabExames.Controls.Add(this.lblCentro);
            this.tabExames.Controls.Add(this.txtCentro);
            this.tabExames.Controls.Add(this.chkTaxaPaga);
            this.tabExames.Controls.Add(this.btnMarcarExame);
            this.tabExames.Controls.Add(this.lblResultado);
            this.tabExames.Controls.Add(this.cmbResultado);
            this.tabExames.Controls.Add(this.btnGuardarResultado);
            this.tabExames.Controls.Add(this.btnTaxaPaga);
            this.tabExames.Location = new System.Drawing.Point(4, 22);
            this.tabExames.Name = "tabExames";
            this.tabExames.Padding = new System.Windows.Forms.Padding(3);
            this.tabExames.Size = new System.Drawing.Size(868, 492);
            this.tabExames.TabIndex = 21;
            this.tabExames.Text = "Exames";
            this.tabExames.UseVisualStyleBackColor = true;
            // 
            // lblFiltroResultado
            // 
            this.lblFiltroResultado.AutoSize = true;
            this.lblFiltroResultado.Location = new System.Drawing.Point(6, 10);
            this.lblFiltroResultado.Name = "lblFiltroResultado";
            this.lblFiltroResultado.Size = new System.Drawing.Size(45, 13);
            this.lblFiltroResultado.TabIndex = 22;
            this.lblFiltroResultado.Text = "Mostrar";
            // 
            // cmbFiltroResultado
            // 
            this.cmbFiltroResultado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFiltroResultado.FormattingEnabled = true;
            this.cmbFiltroResultado.Location = new System.Drawing.Point(56, 6);
            this.cmbFiltroResultado.Name = "cmbFiltroResultado";
            this.cmbFiltroResultado.Size = new System.Drawing.Size(110, 21);
            this.cmbFiltroResultado.TabIndex = 23;
            this.cmbFiltroResultado.SelectedIndexChanged += new System.EventHandler(this.cmbFiltroResultado_SelectedIndexChanged);
            // 
            // dgvExames
            // 
            this.dgvExames.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvExames.AllowUserToAddRows = false;
            this.dgvExames.AllowUserToDeleteRows = false;
            this.dgvExames.AllowUserToResizeRows = false;
            this.dgvExames.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvExames.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvExames.Location = new System.Drawing.Point(6, 34);
            this.dgvExames.MultiSelect = false;
            this.dgvExames.Name = "dgvExames";
            this.dgvExames.ReadOnly = true;
            this.dgvExames.RowHeadersVisible = false;
            this.dgvExames.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvExames.Size = new System.Drawing.Size(856, 252);
            this.dgvExames.TabIndex = 24;
            // 
            // lblCategoria
            // 
            this.lblCategoria.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblCategoria.AutoSize = true;
            this.lblCategoria.Location = new System.Drawing.Point(6, 304);
            this.lblCategoria.Name = "lblCategoria";
            this.lblCategoria.Size = new System.Drawing.Size(56, 13);
            this.lblCategoria.TabIndex = 25;
            this.lblCategoria.Text = "Categoria";
            // 
            // cmbCategoria
            // 
            this.cmbCategoria.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.cmbCategoria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategoria.FormattingEnabled = true;
            this.cmbCategoria.Location = new System.Drawing.Point(70, 301);
            this.cmbCategoria.Name = "cmbCategoria";
            this.cmbCategoria.Size = new System.Drawing.Size(80, 21);
            this.cmbCategoria.TabIndex = 26;
            // 
            // lblTipo
            // 
            this.lblTipo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblTipo.AutoSize = true;
            this.lblTipo.Location = new System.Drawing.Point(170, 304);
            this.lblTipo.Name = "lblTipo";
            this.lblTipo.Size = new System.Drawing.Size(28, 13);
            this.lblTipo.TabIndex = 27;
            this.lblTipo.Text = "Tipo";
            // 
            // cmbTipo
            // 
            this.cmbTipo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.cmbTipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipo.FormattingEnabled = true;
            this.cmbTipo.Location = new System.Drawing.Point(205, 301);
            this.cmbTipo.Name = "cmbTipo";
            this.cmbTipo.Size = new System.Drawing.Size(90, 21);
            this.cmbTipo.TabIndex = 28;
            // 
            // lblDataExame
            // 
            this.lblDataExame.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblDataExame.AutoSize = true;
            this.lblDataExame.Location = new System.Drawing.Point(315, 304);
            this.lblDataExame.Name = "lblDataExame";
            this.lblDataExame.Size = new System.Drawing.Size(67, 13);
            this.lblDataExame.TabIndex = 29;
            this.lblDataExame.Text = "Data e hora";
            // 
            // dtpExame
            // 
            this.dtpExame.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.dtpExame.CustomFormat = "dd/MM/yyyy HH:mm";
            this.dtpExame.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpExame.Location = new System.Drawing.Point(385, 301);
            this.dtpExame.Name = "dtpExame";
            this.dtpExame.Size = new System.Drawing.Size(130, 20);
            this.dtpExame.TabIndex = 30;
            // 
            // lblCentro
            // 
            this.lblCentro.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblCentro.AutoSize = true;
            this.lblCentro.Location = new System.Drawing.Point(535, 304);
            this.lblCentro.Name = "lblCentro";
            this.lblCentro.Size = new System.Drawing.Size(39, 13);
            this.lblCentro.TabIndex = 31;
            this.lblCentro.Text = "Centro";
            // 
            // txtCentro
            // 
            this.txtCentro.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtCentro.Location = new System.Drawing.Point(580, 301);
            this.txtCentro.MaxLength = 60;
            this.txtCentro.Name = "txtCentro";
            this.txtCentro.Size = new System.Drawing.Size(160, 20);
            this.txtCentro.TabIndex = 32;
            // 
            // chkTaxaPaga
            // 
            this.chkTaxaPaga.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.chkTaxaPaga.AutoSize = true;
            this.chkTaxaPaga.Location = new System.Drawing.Point(9, 336);
            this.chkTaxaPaga.Name = "chkTaxaPaga";
            this.chkTaxaPaga.Size = new System.Drawing.Size(128, 17);
            this.chkTaxaPaga.TabIndex = 33;
            this.chkTaxaPaga.Text = "Taxa do IMT já paga";
            this.chkTaxaPaga.UseVisualStyleBackColor = true;
            // 
            // btnMarcarExame
            // 
            this.btnMarcarExame.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnMarcarExame.Location = new System.Drawing.Point(580, 330);
            this.btnMarcarExame.Name = "btnMarcarExame";
            this.btnMarcarExame.Size = new System.Drawing.Size(160, 30);
            this.btnMarcarExame.TabIndex = 34;
            this.btnMarcarExame.Text = "Marcar exame";
            this.btnMarcarExame.UseVisualStyleBackColor = true;
            this.btnMarcarExame.Click += new System.EventHandler(this.btnMarcarExame_Click);
            // 
            // lblResultado
            // 
            this.lblResultado.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblResultado.AutoSize = true;
            this.lblResultado.Location = new System.Drawing.Point(6, 386);
            this.lblResultado.Name = "lblResultado";
            this.lblResultado.Size = new System.Drawing.Size(174, 13);
            this.lblResultado.TabIndex = 35;
            this.lblResultado.Text = "Resultado do exame selecionado";
            // 
            // cmbResultado
            // 
            this.cmbResultado.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.cmbResultado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbResultado.FormattingEnabled = true;
            this.cmbResultado.Location = new System.Drawing.Point(185, 383);
            this.cmbResultado.Name = "cmbResultado";
            this.cmbResultado.Size = new System.Drawing.Size(110, 21);
            this.cmbResultado.TabIndex = 36;
            // 
            // btnGuardarResultado
            // 
            this.btnGuardarResultado.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnGuardarResultado.Location = new System.Drawing.Point(305, 378);
            this.btnGuardarResultado.Name = "btnGuardarResultado";
            this.btnGuardarResultado.Size = new System.Drawing.Size(140, 30);
            this.btnGuardarResultado.TabIndex = 37;
            this.btnGuardarResultado.Text = "Guardar resultado";
            this.btnGuardarResultado.UseVisualStyleBackColor = true;
            this.btnGuardarResultado.Click += new System.EventHandler(this.btnGuardarResultado_Click);
            // 
            // btnTaxaPaga
            // 
            this.btnTaxaPaga.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnTaxaPaga.Location = new System.Drawing.Point(455, 378);
            this.btnTaxaPaga.Name = "btnTaxaPaga";
            this.btnTaxaPaga.Size = new System.Drawing.Size(190, 30);
            this.btnTaxaPaga.TabIndex = 38;
            this.btnTaxaPaga.Text = "Registar a taxa do IMT como paga";
            this.btnTaxaPaga.UseVisualStyleBackColor = true;
            this.btnTaxaPaga.Click += new System.EventHandler(this.btnTaxaPaga_Click);
            // 
            // FormPagamentosExames
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.lblPesquisa);
            this.Controls.Add(this.txtPesquisa);
            this.Controls.Add(this.lblFiltroEstado);
            this.Controls.Add(this.cmbFiltroEstado);
            this.Controls.Add(this.lblInscricao);
            this.Controls.Add(this.cmbInscricao);
            this.Controls.Add(this.lblResumo);
            this.Controls.Add(this.tabs);
            this.MinimumSize = new System.Drawing.Size(916, 639);
            this.Name = "FormPagamentosExames";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Pagamentos e exames";
            this.Load += new System.EventHandler(this.FormPagamentosExames_Load);
            this.tabs.ResumeLayout(false);
            this.tabPagamentos.ResumeLayout(false);
            this.tabPagamentos.PerformLayout();
            this.tabExames.ResumeLayout(false);
            this.tabExames.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPagamentos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numValor)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvExames)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblPesquisa;
        private System.Windows.Forms.TextBox txtPesquisa;
        private System.Windows.Forms.Label lblFiltroEstado;
        private System.Windows.Forms.ComboBox cmbFiltroEstado;
        private System.Windows.Forms.Label lblInscricao;
        private System.Windows.Forms.ComboBox cmbInscricao;
        private System.Windows.Forms.Label lblResumo;
        private System.Windows.Forms.TabControl tabs;
        private System.Windows.Forms.TabPage tabPagamentos;
        private System.Windows.Forms.Label lblFiltroPagamento;
        private System.Windows.Forms.ComboBox cmbFiltroPagamento;
        private System.Windows.Forms.DataGridView dgvPagamentos;
        private System.Windows.Forms.Label lblValor;
        private System.Windows.Forms.NumericUpDown numValor;
        private System.Windows.Forms.Label lblMetodo;
        private System.Windows.Forms.ComboBox cmbMetodo;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.ComboBox cmbEstado;
        private System.Windows.Forms.Button btnRegistarPagamento;
        private System.Windows.Forms.Button btnMarcarPago;
        private System.Windows.Forms.Button btnAnular;
        private System.Windows.Forms.TabPage tabExames;
        private System.Windows.Forms.Label lblFiltroResultado;
        private System.Windows.Forms.ComboBox cmbFiltroResultado;
        private System.Windows.Forms.DataGridView dgvExames;
        private System.Windows.Forms.Label lblCategoria;
        private System.Windows.Forms.ComboBox cmbCategoria;
        private System.Windows.Forms.Label lblTipo;
        private System.Windows.Forms.ComboBox cmbTipo;
        private System.Windows.Forms.Label lblDataExame;
        private System.Windows.Forms.DateTimePicker dtpExame;
        private System.Windows.Forms.Label lblCentro;
        private System.Windows.Forms.TextBox txtCentro;
        private System.Windows.Forms.CheckBox chkTaxaPaga;
        private System.Windows.Forms.Button btnMarcarExame;
        private System.Windows.Forms.Label lblResultado;
        private System.Windows.Forms.ComboBox cmbResultado;
        private System.Windows.Forms.Button btnGuardarResultado;
        private System.Windows.Forms.Button btnTaxaPaga;
    }
}
