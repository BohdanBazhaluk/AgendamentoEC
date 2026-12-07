namespace EscolaConducao.Formularios
{
    partial class FormAlunos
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
            this.dgvAlunos = new System.Windows.Forms.DataGridView();
            this.grpAluno = new System.Windows.Forms.GroupBox();
            this.lblNome = new System.Windows.Forms.Label();
            this.txtNome = new System.Windows.Forms.TextBox();
            this.lblNif = new System.Windows.Forms.Label();
            this.txtNif = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblTelefone = new System.Windows.Forms.Label();
            this.txtTelefone = new System.Windows.Forms.TextBox();
            this.lblNascimento = new System.Windows.Forms.Label();
            this.dtpNascimento = new System.Windows.Forms.DateTimePicker();
            this.btnNovo = new System.Windows.Forms.Button();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.lblUtilizador = new System.Windows.Forms.Label();
            this.txtUtilizador = new System.Windows.Forms.TextBox();
            this.lblPalavraPasse = new System.Windows.Forms.Label();
            this.txtPalavraPasse = new System.Windows.Forms.TextBox();
            this.btnAcesso = new System.Windows.Forms.Button();
            this.grpInscricoes = new System.Windows.Forms.GroupBox();
            this.dgvInscricoes = new System.Windows.Forms.DataGridView();
            this.lblEstadoInscricao = new System.Windows.Forms.Label();
            this.cmbEstadoInscricao = new System.Windows.Forms.ComboBox();
            this.btnAlterarEstado = new System.Windows.Forms.Button();
            this.lblNovaInscricao = new System.Windows.Forms.Label();
            this.lblPacote = new System.Windows.Forms.Label();
            this.cmbPacote = new System.Windows.Forms.ComboBox();
            this.lblLicenca = new System.Windows.Forms.Label();
            this.txtLicenca = new System.Windows.Forms.TextBox();
            this.lblDataLicenca = new System.Windows.Forms.Label();
            this.dtpLicenca = new System.Windows.Forms.DateTimePicker();
            this.lblValor = new System.Windows.Forms.Label();
            this.numValor = new System.Windows.Forms.NumericUpDown();
            this.lblMetodo = new System.Windows.Forms.Label();
            this.cmbMetodo = new System.Windows.Forms.ComboBox();
            this.lblEstadoPagamento = new System.Windows.Forms.Label();
            this.cmbEstadoPagamento = new System.Windows.Forms.ComboBox();
            this.btnInscrever = new System.Windows.Forms.Button();
            this.grpAluno.SuspendLayout();
            this.grpInscricoes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAlunos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInscricoes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numValor)).BeginInit();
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
            this.txtPesquisa.Size = new System.Drawing.Size(250, 20);
            this.txtPesquisa.TabIndex = 1;
            this.txtPesquisa.TextChanged += new System.EventHandler(this.txtPesquisa_TextChanged);
            // 
            // dgvAlunos
            // 
            this.dgvAlunos.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvAlunos.AllowUserToAddRows = false;
            this.dgvAlunos.AllowUserToDeleteRows = false;
            this.dgvAlunos.AllowUserToResizeRows = false;
            this.dgvAlunos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAlunos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAlunos.Location = new System.Drawing.Point(12, 40);
            this.dgvAlunos.MultiSelect = false;
            this.dgvAlunos.Name = "dgvAlunos";
            this.dgvAlunos.ReadOnly = true;
            this.dgvAlunos.RowHeadersVisible = false;
            this.dgvAlunos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAlunos.Size = new System.Drawing.Size(560, 222);
            this.dgvAlunos.TabIndex = 2;
            this.dgvAlunos.SelectionChanged += new System.EventHandler(this.dgvAlunos_SelectionChanged);
            // 
            // grpAluno
            // 
            this.grpAluno.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.grpAluno.Controls.Add(this.lblNome);
            this.grpAluno.Controls.Add(this.txtNome);
            this.grpAluno.Controls.Add(this.lblNif);
            this.grpAluno.Controls.Add(this.txtNif);
            this.grpAluno.Controls.Add(this.lblEmail);
            this.grpAluno.Controls.Add(this.txtEmail);
            this.grpAluno.Controls.Add(this.lblTelefone);
            this.grpAluno.Controls.Add(this.txtTelefone);
            this.grpAluno.Controls.Add(this.lblNascimento);
            this.grpAluno.Controls.Add(this.dtpNascimento);
            this.grpAluno.Controls.Add(this.btnNovo);
            this.grpAluno.Controls.Add(this.btnGuardar);
            this.grpAluno.Controls.Add(this.lblUtilizador);
            this.grpAluno.Controls.Add(this.txtUtilizador);
            this.grpAluno.Controls.Add(this.lblPalavraPasse);
            this.grpAluno.Controls.Add(this.txtPalavraPasse);
            this.grpAluno.Controls.Add(this.btnAcesso);
            this.grpAluno.Location = new System.Drawing.Point(584, 12);
            this.grpAluno.Name = "grpAluno";
            this.grpAluno.Size = new System.Drawing.Size(304, 250);
            this.grpAluno.TabIndex = 3;
            this.grpAluno.TabStop = false;
            this.grpAluno.Text = "Aluno";
            // 
            // lblNome
            // 
            this.lblNome.AutoSize = true;
            this.lblNome.Location = new System.Drawing.Point(12, 25);
            this.lblNome.Name = "lblNome";
            this.lblNome.Size = new System.Drawing.Size(28, 13);
            this.lblNome.TabIndex = 4;
            this.lblNome.Text = "Nome";
            // 
            // txtNome
            // 
            this.txtNome.Location = new System.Drawing.Point(118, 22);
            this.txtNome.MaxLength = 100;
            this.txtNome.Name = "txtNome";
            this.txtNome.Size = new System.Drawing.Size(172, 20);
            this.txtNome.TabIndex = 5;
            // 
            // lblNif
            // 
            this.lblNif.AutoSize = true;
            this.lblNif.Location = new System.Drawing.Point(12, 51);
            this.lblNif.Name = "lblNif";
            this.lblNif.Size = new System.Drawing.Size(22, 13);
            this.lblNif.TabIndex = 6;
            this.lblNif.Text = "NIF";
            // 
            // txtNif
            // 
            this.txtNif.Location = new System.Drawing.Point(118, 48);
            this.txtNif.MaxLength = 9;
            this.txtNif.Name = "txtNif";
            this.txtNif.Size = new System.Drawing.Size(100, 20);
            this.txtNif.TabIndex = 7;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(12, 77);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(34, 13);
            this.lblEmail.TabIndex = 8;
            this.lblEmail.Text = "Email";
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(118, 74);
            this.txtEmail.MaxLength = 100;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(172, 20);
            this.txtEmail.TabIndex = 9;
            // 
            // lblTelefone
            // 
            this.lblTelefone.AutoSize = true;
            this.lblTelefone.Location = new System.Drawing.Point(12, 103);
            this.lblTelefone.Name = "lblTelefone";
            this.lblTelefone.Size = new System.Drawing.Size(50, 13);
            this.lblTelefone.TabIndex = 10;
            this.lblTelefone.Text = "Telefone";
            // 
            // txtTelefone
            // 
            this.txtTelefone.Location = new System.Drawing.Point(118, 100);
            this.txtTelefone.MaxLength = 20;
            this.txtTelefone.Name = "txtTelefone";
            this.txtTelefone.Size = new System.Drawing.Size(120, 20);
            this.txtTelefone.TabIndex = 11;
            // 
            // lblNascimento
            // 
            this.lblNascimento.AutoSize = true;
            this.lblNascimento.Location = new System.Drawing.Point(12, 129);
            this.lblNascimento.Name = "lblNascimento";
            this.lblNascimento.Size = new System.Drawing.Size(106, 13);
            this.lblNascimento.TabIndex = 12;
            this.lblNascimento.Text = "Data de nascimento";
            // 
            // dtpNascimento
            // 
            this.dtpNascimento.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpNascimento.Location = new System.Drawing.Point(118, 126);
            this.dtpNascimento.Name = "dtpNascimento";
            this.dtpNascimento.Size = new System.Drawing.Size(100, 20);
            this.dtpNascimento.TabIndex = 13;
            // 
            // btnNovo
            // 
            this.btnNovo.Location = new System.Drawing.Point(118, 152);
            this.btnNovo.Name = "btnNovo";
            this.btnNovo.Size = new System.Drawing.Size(82, 26);
            this.btnNovo.TabIndex = 14;
            this.btnNovo.Text = "Novo";
            this.btnNovo.UseVisualStyleBackColor = true;
            this.btnNovo.Click += new System.EventHandler(this.btnNovo_Click);
            // 
            // btnGuardar
            // 
            this.btnGuardar.Location = new System.Drawing.Point(208, 152);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(82, 26);
            this.btnGuardar.TabIndex = 15;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // lblUtilizador
            // 
            this.lblUtilizador.AutoSize = true;
            this.lblUtilizador.Location = new System.Drawing.Point(12, 193);
            this.lblUtilizador.Name = "lblUtilizador";
            this.lblUtilizador.Size = new System.Drawing.Size(62, 13);
            this.lblUtilizador.TabIndex = 16;
            this.lblUtilizador.Text = "Utilizador";
            // 
            // txtUtilizador
            // 
            this.txtUtilizador.Location = new System.Drawing.Point(118, 190);
            this.txtUtilizador.MaxLength = 30;
            this.txtUtilizador.Name = "txtUtilizador";
            this.txtUtilizador.Size = new System.Drawing.Size(172, 20);
            this.txtUtilizador.TabIndex = 17;
            // 
            // lblPalavraPasse
            // 
            this.lblPalavraPasse.AutoSize = true;
            this.lblPalavraPasse.Location = new System.Drawing.Point(12, 219);
            this.lblPalavraPasse.Name = "lblPalavraPasse";
            this.lblPalavraPasse.Size = new System.Drawing.Size(78, 13);
            this.lblPalavraPasse.TabIndex = 18;
            this.lblPalavraPasse.Text = "Palavra-passe";
            // 
            // txtPalavraPasse
            // 
            this.txtPalavraPasse.Location = new System.Drawing.Point(118, 216);
            this.txtPalavraPasse.MaxLength = 100;
            this.txtPalavraPasse.Name = "txtPalavraPasse";
            this.txtPalavraPasse.Size = new System.Drawing.Size(86, 20);
            this.txtPalavraPasse.TabIndex = 19;
            this.txtPalavraPasse.UseSystemPasswordChar = true;
            // 
            // btnAcesso
            // 
            this.btnAcesso.Location = new System.Drawing.Point(210, 213);
            this.btnAcesso.Name = "btnAcesso";
            this.btnAcesso.Size = new System.Drawing.Size(80, 26);
            this.btnAcesso.TabIndex = 20;
            this.btnAcesso.Text = "Dar acesso";
            this.btnAcesso.UseVisualStyleBackColor = true;
            this.btnAcesso.Click += new System.EventHandler(this.btnAcesso_Click);
            // 
            // grpInscricoes
            // 
            this.grpInscricoes.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpInscricoes.Controls.Add(this.dgvInscricoes);
            this.grpInscricoes.Controls.Add(this.lblEstadoInscricao);
            this.grpInscricoes.Controls.Add(this.cmbEstadoInscricao);
            this.grpInscricoes.Controls.Add(this.btnAlterarEstado);
            this.grpInscricoes.Controls.Add(this.lblNovaInscricao);
            this.grpInscricoes.Controls.Add(this.lblPacote);
            this.grpInscricoes.Controls.Add(this.cmbPacote);
            this.grpInscricoes.Controls.Add(this.lblLicenca);
            this.grpInscricoes.Controls.Add(this.txtLicenca);
            this.grpInscricoes.Controls.Add(this.lblDataLicenca);
            this.grpInscricoes.Controls.Add(this.dtpLicenca);
            this.grpInscricoes.Controls.Add(this.lblValor);
            this.grpInscricoes.Controls.Add(this.numValor);
            this.grpInscricoes.Controls.Add(this.lblMetodo);
            this.grpInscricoes.Controls.Add(this.cmbMetodo);
            this.grpInscricoes.Controls.Add(this.lblEstadoPagamento);
            this.grpInscricoes.Controls.Add(this.cmbEstadoPagamento);
            this.grpInscricoes.Controls.Add(this.btnInscrever);
            this.grpInscricoes.Location = new System.Drawing.Point(12, 272);
            this.grpInscricoes.Name = "grpInscricoes";
            this.grpInscricoes.Size = new System.Drawing.Size(876, 336);
            this.grpInscricoes.TabIndex = 21;
            this.grpInscricoes.TabStop = false;
            this.grpInscricoes.Text = "Inscrições do aluno selecionado";
            // 
            // dgvInscricoes
            // 
            this.dgvInscricoes.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvInscricoes.AllowUserToAddRows = false;
            this.dgvInscricoes.AllowUserToDeleteRows = false;
            this.dgvInscricoes.AllowUserToResizeRows = false;
            this.dgvInscricoes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvInscricoes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInscricoes.Location = new System.Drawing.Point(12, 22);
            this.dgvInscricoes.MultiSelect = false;
            this.dgvInscricoes.Name = "dgvInscricoes";
            this.dgvInscricoes.ReadOnly = true;
            this.dgvInscricoes.RowHeadersVisible = false;
            this.dgvInscricoes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvInscricoes.Size = new System.Drawing.Size(852, 140);
            this.dgvInscricoes.TabIndex = 22;
            this.dgvInscricoes.SelectionChanged += new System.EventHandler(this.dgvInscricoes_SelectionChanged);
            // 
            // lblEstadoInscricao
            // 
            this.lblEstadoInscricao.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblEstadoInscricao.AutoSize = true;
            this.lblEstadoInscricao.Location = new System.Drawing.Point(12, 178);
            this.lblEstadoInscricao.Name = "lblEstadoInscricao";
            this.lblEstadoInscricao.Size = new System.Drawing.Size(179, 13);
            this.lblEstadoInscricao.TabIndex = 23;
            this.lblEstadoInscricao.Text = "Estado da inscrição selecionada";
            // 
            // cmbEstadoInscricao
            // 
            this.cmbEstadoInscricao.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.cmbEstadoInscricao.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEstadoInscricao.FormattingEnabled = true;
            this.cmbEstadoInscricao.Location = new System.Drawing.Point(190, 175);
            this.cmbEstadoInscricao.Name = "cmbEstadoInscricao";
            this.cmbEstadoInscricao.Size = new System.Drawing.Size(120, 21);
            this.cmbEstadoInscricao.TabIndex = 24;
            // 
            // btnAlterarEstado
            // 
            this.btnAlterarEstado.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnAlterarEstado.Location = new System.Drawing.Point(320, 171);
            this.btnAlterarEstado.Name = "btnAlterarEstado";
            this.btnAlterarEstado.Size = new System.Drawing.Size(110, 28);
            this.btnAlterarEstado.TabIndex = 25;
            this.btnAlterarEstado.Text = "Alterar estado";
            this.btnAlterarEstado.UseVisualStyleBackColor = true;
            this.btnAlterarEstado.Click += new System.EventHandler(this.btnAlterarEstado_Click);
            // 
            // lblNovaInscricao
            // 
            this.lblNovaInscricao.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblNovaInscricao.AutoSize = true;
            this.lblNovaInscricao.Location = new System.Drawing.Point(12, 226);
            this.lblNovaInscricao.Name = "lblNovaInscricao";
            this.lblNovaInscricao.Size = new System.Drawing.Size(353, 13);
            this.lblNovaInscricao.TabIndex = 26;
            this.lblNovaInscricao.Text = "Nova inscrição do aluno selecionado, com o primeiro pagamento:";
            // 
            // lblPacote
            // 
            this.lblPacote.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblPacote.AutoSize = true;
            this.lblPacote.Location = new System.Drawing.Point(12, 256);
            this.lblPacote.Name = "lblPacote";
            this.lblPacote.Size = new System.Drawing.Size(39, 13);
            this.lblPacote.TabIndex = 27;
            this.lblPacote.Text = "Pacote";
            // 
            // cmbPacote
            // 
            this.cmbPacote.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.cmbPacote.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPacote.FormattingEnabled = true;
            this.cmbPacote.Location = new System.Drawing.Point(110, 253);
            this.cmbPacote.Name = "cmbPacote";
            this.cmbPacote.Size = new System.Drawing.Size(200, 21);
            this.cmbPacote.TabIndex = 28;
            // 
            // lblLicenca
            // 
            this.lblLicenca.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblLicenca.AutoSize = true;
            this.lblLicenca.Location = new System.Drawing.Point(330, 256);
            this.lblLicenca.Name = "lblLicenca";
            this.lblLicenca.Size = new System.Drawing.Size(84, 13);
            this.lblLicenca.TabIndex = 29;
            this.lblLicenca.Text = "N.º da licença";
            // 
            // txtLicenca
            // 
            this.txtLicenca.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtLicenca.Location = new System.Drawing.Point(420, 253);
            this.txtLicenca.MaxLength = 20;
            this.txtLicenca.Name = "txtLicenca";
            this.txtLicenca.Size = new System.Drawing.Size(130, 20);
            this.txtLicenca.TabIndex = 30;
            // 
            // lblDataLicenca
            // 
            this.lblDataLicenca.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblDataLicenca.AutoSize = true;
            this.lblDataLicenca.Location = new System.Drawing.Point(570, 256);
            this.lblDataLicenca.Name = "lblDataLicenca";
            this.lblDataLicenca.Size = new System.Drawing.Size(90, 13);
            this.lblDataLicenca.TabIndex = 31;
            this.lblDataLicenca.Text = "Data da licença";
            // 
            // dtpLicenca
            // 
            this.dtpLicenca.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.dtpLicenca.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpLicenca.Location = new System.Drawing.Point(665, 253);
            this.dtpLicenca.Name = "dtpLicenca";
            this.dtpLicenca.Size = new System.Drawing.Size(100, 20);
            this.dtpLicenca.TabIndex = 32;
            // 
            // lblValor
            // 
            this.lblValor.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblValor.AutoSize = true;
            this.lblValor.Location = new System.Drawing.Point(12, 290);
            this.lblValor.Name = "lblValor";
            this.lblValor.Size = new System.Drawing.Size(56, 13);
            this.lblValor.TabIndex = 33;
            this.lblValor.Text = "Valor (€)";
            // 
            // numValor
            // 
            this.numValor.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.numValor.DecimalPlaces = 2;
            this.numValor.Location = new System.Drawing.Point(110, 288);
            this.numValor.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.numValor.Name = "numValor";
            this.numValor.Size = new System.Drawing.Size(90, 20);
            this.numValor.TabIndex = 34;
            // 
            // lblMetodo
            // 
            this.lblMetodo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblMetodo.AutoSize = true;
            this.lblMetodo.Location = new System.Drawing.Point(330, 290);
            this.lblMetodo.Name = "lblMetodo";
            this.lblMetodo.Size = new System.Drawing.Size(39, 13);
            this.lblMetodo.TabIndex = 35;
            this.lblMetodo.Text = "Método";
            // 
            // cmbMetodo
            // 
            this.cmbMetodo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.cmbMetodo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMetodo.FormattingEnabled = true;
            this.cmbMetodo.Location = new System.Drawing.Point(420, 287);
            this.cmbMetodo.Name = "cmbMetodo";
            this.cmbMetodo.Size = new System.Drawing.Size(130, 21);
            this.cmbMetodo.TabIndex = 36;
            // 
            // lblEstadoPagamento
            // 
            this.lblEstadoPagamento.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblEstadoPagamento.AutoSize = true;
            this.lblEstadoPagamento.Location = new System.Drawing.Point(570, 290);
            this.lblEstadoPagamento.Name = "lblEstadoPagamento";
            this.lblEstadoPagamento.Size = new System.Drawing.Size(39, 13);
            this.lblEstadoPagamento.TabIndex = 37;
            this.lblEstadoPagamento.Text = "Estado";
            // 
            // cmbEstadoPagamento
            // 
            this.cmbEstadoPagamento.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.cmbEstadoPagamento.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEstadoPagamento.FormattingEnabled = true;
            this.cmbEstadoPagamento.Location = new System.Drawing.Point(665, 287);
            this.cmbEstadoPagamento.Name = "cmbEstadoPagamento";
            this.cmbEstadoPagamento.Size = new System.Drawing.Size(100, 21);
            this.cmbEstadoPagamento.TabIndex = 38;
            // 
            // btnInscrever
            // 
            this.btnInscrever.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnInscrever.Location = new System.Drawing.Point(775, 284);
            this.btnInscrever.Name = "btnInscrever";
            this.btnInscrever.Size = new System.Drawing.Size(89, 28);
            this.btnInscrever.TabIndex = 39;
            this.btnInscrever.Text = "Inscrever";
            this.btnInscrever.UseVisualStyleBackColor = true;
            this.btnInscrever.Click += new System.EventHandler(this.btnInscrever_Click);
            // 
            // FormAlunos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 620);
            this.Controls.Add(this.lblPesquisa);
            this.Controls.Add(this.txtPesquisa);
            this.Controls.Add(this.dgvAlunos);
            this.Controls.Add(this.grpAluno);
            this.Controls.Add(this.grpInscricoes);
            this.MinimumSize = new System.Drawing.Size(916, 659);
            this.Name = "FormAlunos";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Alunos e inscrições";
            this.Load += new System.EventHandler(this.FormAlunos_Load);
            this.grpAluno.ResumeLayout(false);
            this.grpAluno.PerformLayout();
            this.grpInscricoes.ResumeLayout(false);
            this.grpInscricoes.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAlunos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInscricoes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numValor)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblPesquisa;
        private System.Windows.Forms.TextBox txtPesquisa;
        private System.Windows.Forms.DataGridView dgvAlunos;
        private System.Windows.Forms.GroupBox grpAluno;
        private System.Windows.Forms.Label lblNome;
        private System.Windows.Forms.TextBox txtNome;
        private System.Windows.Forms.Label lblNif;
        private System.Windows.Forms.TextBox txtNif;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblTelefone;
        private System.Windows.Forms.TextBox txtTelefone;
        private System.Windows.Forms.Label lblNascimento;
        private System.Windows.Forms.DateTimePicker dtpNascimento;
        private System.Windows.Forms.Button btnNovo;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Label lblUtilizador;
        private System.Windows.Forms.TextBox txtUtilizador;
        private System.Windows.Forms.Label lblPalavraPasse;
        private System.Windows.Forms.TextBox txtPalavraPasse;
        private System.Windows.Forms.Button btnAcesso;
        private System.Windows.Forms.GroupBox grpInscricoes;
        private System.Windows.Forms.DataGridView dgvInscricoes;
        private System.Windows.Forms.Label lblEstadoInscricao;
        private System.Windows.Forms.ComboBox cmbEstadoInscricao;
        private System.Windows.Forms.Button btnAlterarEstado;
        private System.Windows.Forms.Label lblNovaInscricao;
        private System.Windows.Forms.Label lblPacote;
        private System.Windows.Forms.ComboBox cmbPacote;
        private System.Windows.Forms.Label lblLicenca;
        private System.Windows.Forms.TextBox txtLicenca;
        private System.Windows.Forms.Label lblDataLicenca;
        private System.Windows.Forms.DateTimePicker dtpLicenca;
        private System.Windows.Forms.Label lblValor;
        private System.Windows.Forms.NumericUpDown numValor;
        private System.Windows.Forms.Label lblMetodo;
        private System.Windows.Forms.ComboBox cmbMetodo;
        private System.Windows.Forms.Label lblEstadoPagamento;
        private System.Windows.Forms.ComboBox cmbEstadoPagamento;
        private System.Windows.Forms.Button btnInscrever;
    }
}
