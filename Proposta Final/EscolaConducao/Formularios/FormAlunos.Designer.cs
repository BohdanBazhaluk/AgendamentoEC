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
            // dgvAlunos
            // 
            this.dgvAlunos.AllowUserToAddRows = false;
            this.dgvAlunos.AllowUserToDeleteRows = false;
            this.dgvAlunos.AllowUserToResizeRows = false;
            this.dgvAlunos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAlunos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAlunos.Location = new System.Drawing.Point(12, 12);
            this.dgvAlunos.MultiSelect = false;
            this.dgvAlunos.Name = "dgvAlunos";
            this.dgvAlunos.ReadOnly = true;
            this.dgvAlunos.RowHeadersVisible = false;
            this.dgvAlunos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAlunos.Size = new System.Drawing.Size(560, 230);
            this.dgvAlunos.TabIndex = 0;
            this.dgvAlunos.SelectionChanged += new System.EventHandler(this.dgvAlunos_SelectionChanged);
            // 
            // grpAluno
            // 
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
            this.grpAluno.Location = new System.Drawing.Point(584, 12);
            this.grpAluno.Name = "grpAluno";
            this.grpAluno.Size = new System.Drawing.Size(304, 230);
            this.grpAluno.TabIndex = 1;
            this.grpAluno.TabStop = false;
            this.grpAluno.Text = "Aluno";
            // 
            // lblNome
            // 
            this.lblNome.AutoSize = true;
            this.lblNome.Location = new System.Drawing.Point(12, 25);
            this.lblNome.Name = "lblNome";
            this.lblNome.Size = new System.Drawing.Size(28, 13);
            this.lblNome.TabIndex = 2;
            this.lblNome.Text = "Nome";
            // 
            // txtNome
            // 
            this.txtNome.Location = new System.Drawing.Point(118, 22);
            this.txtNome.MaxLength = 100;
            this.txtNome.Name = "txtNome";
            this.txtNome.Size = new System.Drawing.Size(172, 20);
            this.txtNome.TabIndex = 3;
            // 
            // lblNif
            // 
            this.lblNif.AutoSize = true;
            this.lblNif.Location = new System.Drawing.Point(12, 51);
            this.lblNif.Name = "lblNif";
            this.lblNif.Size = new System.Drawing.Size(22, 13);
            this.lblNif.TabIndex = 4;
            this.lblNif.Text = "NIF";
            // 
            // txtNif
            // 
            this.txtNif.Location = new System.Drawing.Point(118, 48);
            this.txtNif.MaxLength = 9;
            this.txtNif.Name = "txtNif";
            this.txtNif.Size = new System.Drawing.Size(100, 20);
            this.txtNif.TabIndex = 5;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(12, 77);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(34, 13);
            this.lblEmail.TabIndex = 6;
            this.lblEmail.Text = "Email";
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(118, 74);
            this.txtEmail.MaxLength = 100;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(172, 20);
            this.txtEmail.TabIndex = 7;
            // 
            // lblTelefone
            // 
            this.lblTelefone.AutoSize = true;
            this.lblTelefone.Location = new System.Drawing.Point(12, 103);
            this.lblTelefone.Name = "lblTelefone";
            this.lblTelefone.Size = new System.Drawing.Size(50, 13);
            this.lblTelefone.TabIndex = 8;
            this.lblTelefone.Text = "Telefone";
            // 
            // txtTelefone
            // 
            this.txtTelefone.Location = new System.Drawing.Point(118, 100);
            this.txtTelefone.MaxLength = 20;
            this.txtTelefone.Name = "txtTelefone";
            this.txtTelefone.Size = new System.Drawing.Size(120, 20);
            this.txtTelefone.TabIndex = 9;
            // 
            // lblNascimento
            // 
            this.lblNascimento.AutoSize = true;
            this.lblNascimento.Location = new System.Drawing.Point(12, 129);
            this.lblNascimento.Name = "lblNascimento";
            this.lblNascimento.Size = new System.Drawing.Size(106, 13);
            this.lblNascimento.TabIndex = 10;
            this.lblNascimento.Text = "Data de nascimento";
            // 
            // dtpNascimento
            // 
            this.dtpNascimento.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpNascimento.Location = new System.Drawing.Point(118, 126);
            this.dtpNascimento.Name = "dtpNascimento";
            this.dtpNascimento.Size = new System.Drawing.Size(100, 20);
            this.dtpNascimento.TabIndex = 11;
            // 
            // btnNovo
            // 
            this.btnNovo.Location = new System.Drawing.Point(118, 188);
            this.btnNovo.Name = "btnNovo";
            this.btnNovo.Size = new System.Drawing.Size(82, 28);
            this.btnNovo.TabIndex = 12;
            this.btnNovo.Text = "Novo";
            this.btnNovo.UseVisualStyleBackColor = true;
            this.btnNovo.Click += new System.EventHandler(this.btnNovo_Click);
            // 
            // btnGuardar
            // 
            this.btnGuardar.Location = new System.Drawing.Point(208, 188);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(82, 28);
            this.btnGuardar.TabIndex = 13;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // grpInscricoes
            // 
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
            this.grpInscricoes.Location = new System.Drawing.Point(12, 252);
            this.grpInscricoes.Name = "grpInscricoes";
            this.grpInscricoes.Size = new System.Drawing.Size(876, 336);
            this.grpInscricoes.TabIndex = 14;
            this.grpInscricoes.TabStop = false;
            this.grpInscricoes.Text = "Inscrições do aluno selecionado";
            // 
            // dgvInscricoes
            // 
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
            this.dgvInscricoes.TabIndex = 15;
            this.dgvInscricoes.SelectionChanged += new System.EventHandler(this.dgvInscricoes_SelectionChanged);
            // 
            // lblEstadoInscricao
            // 
            this.lblEstadoInscricao.AutoSize = true;
            this.lblEstadoInscricao.Location = new System.Drawing.Point(12, 178);
            this.lblEstadoInscricao.Name = "lblEstadoInscricao";
            this.lblEstadoInscricao.Size = new System.Drawing.Size(179, 13);
            this.lblEstadoInscricao.TabIndex = 16;
            this.lblEstadoInscricao.Text = "Estado da inscrição selecionada";
            // 
            // cmbEstadoInscricao
            // 
            this.cmbEstadoInscricao.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEstadoInscricao.FormattingEnabled = true;
            this.cmbEstadoInscricao.Location = new System.Drawing.Point(190, 175);
            this.cmbEstadoInscricao.Name = "cmbEstadoInscricao";
            this.cmbEstadoInscricao.Size = new System.Drawing.Size(120, 21);
            this.cmbEstadoInscricao.TabIndex = 17;
            // 
            // btnAlterarEstado
            // 
            this.btnAlterarEstado.Location = new System.Drawing.Point(320, 171);
            this.btnAlterarEstado.Name = "btnAlterarEstado";
            this.btnAlterarEstado.Size = new System.Drawing.Size(110, 28);
            this.btnAlterarEstado.TabIndex = 18;
            this.btnAlterarEstado.Text = "Alterar estado";
            this.btnAlterarEstado.UseVisualStyleBackColor = true;
            this.btnAlterarEstado.Click += new System.EventHandler(this.btnAlterarEstado_Click);
            // 
            // lblNovaInscricao
            // 
            this.lblNovaInscricao.AutoSize = true;
            this.lblNovaInscricao.Location = new System.Drawing.Point(12, 226);
            this.lblNovaInscricao.Name = "lblNovaInscricao";
            this.lblNovaInscricao.Size = new System.Drawing.Size(353, 13);
            this.lblNovaInscricao.TabIndex = 19;
            this.lblNovaInscricao.Text = "Nova inscrição do aluno selecionado, com o primeiro pagamento:";
            // 
            // lblPacote
            // 
            this.lblPacote.AutoSize = true;
            this.lblPacote.Location = new System.Drawing.Point(12, 256);
            this.lblPacote.Name = "lblPacote";
            this.lblPacote.Size = new System.Drawing.Size(39, 13);
            this.lblPacote.TabIndex = 20;
            this.lblPacote.Text = "Pacote";
            // 
            // cmbPacote
            // 
            this.cmbPacote.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPacote.FormattingEnabled = true;
            this.cmbPacote.Location = new System.Drawing.Point(110, 253);
            this.cmbPacote.Name = "cmbPacote";
            this.cmbPacote.Size = new System.Drawing.Size(200, 21);
            this.cmbPacote.TabIndex = 21;
            // 
            // lblLicenca
            // 
            this.lblLicenca.AutoSize = true;
            this.lblLicenca.Location = new System.Drawing.Point(330, 256);
            this.lblLicenca.Name = "lblLicenca";
            this.lblLicenca.Size = new System.Drawing.Size(84, 13);
            this.lblLicenca.TabIndex = 22;
            this.lblLicenca.Text = "N.º da licença";
            // 
            // txtLicenca
            // 
            this.txtLicenca.Location = new System.Drawing.Point(420, 253);
            this.txtLicenca.MaxLength = 20;
            this.txtLicenca.Name = "txtLicenca";
            this.txtLicenca.Size = new System.Drawing.Size(130, 20);
            this.txtLicenca.TabIndex = 23;
            // 
            // lblDataLicenca
            // 
            this.lblDataLicenca.AutoSize = true;
            this.lblDataLicenca.Location = new System.Drawing.Point(570, 256);
            this.lblDataLicenca.Name = "lblDataLicenca";
            this.lblDataLicenca.Size = new System.Drawing.Size(90, 13);
            this.lblDataLicenca.TabIndex = 24;
            this.lblDataLicenca.Text = "Data da licença";
            // 
            // dtpLicenca
            // 
            this.dtpLicenca.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpLicenca.Location = new System.Drawing.Point(665, 253);
            this.dtpLicenca.Name = "dtpLicenca";
            this.dtpLicenca.Size = new System.Drawing.Size(100, 20);
            this.dtpLicenca.TabIndex = 25;
            // 
            // lblValor
            // 
            this.lblValor.AutoSize = true;
            this.lblValor.Location = new System.Drawing.Point(12, 290);
            this.lblValor.Name = "lblValor";
            this.lblValor.Size = new System.Drawing.Size(56, 13);
            this.lblValor.TabIndex = 26;
            this.lblValor.Text = "Valor (€)";
            // 
            // numValor
            // 
            this.numValor.DecimalPlaces = 2;
            this.numValor.Location = new System.Drawing.Point(110, 288);
            this.numValor.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.numValor.Name = "numValor";
            this.numValor.Size = new System.Drawing.Size(90, 20);
            this.numValor.TabIndex = 27;
            // 
            // lblMetodo
            // 
            this.lblMetodo.AutoSize = true;
            this.lblMetodo.Location = new System.Drawing.Point(330, 290);
            this.lblMetodo.Name = "lblMetodo";
            this.lblMetodo.Size = new System.Drawing.Size(39, 13);
            this.lblMetodo.TabIndex = 28;
            this.lblMetodo.Text = "Método";
            // 
            // cmbMetodo
            // 
            this.cmbMetodo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMetodo.FormattingEnabled = true;
            this.cmbMetodo.Location = new System.Drawing.Point(420, 287);
            this.cmbMetodo.Name = "cmbMetodo";
            this.cmbMetodo.Size = new System.Drawing.Size(130, 21);
            this.cmbMetodo.TabIndex = 29;
            // 
            // lblEstadoPagamento
            // 
            this.lblEstadoPagamento.AutoSize = true;
            this.lblEstadoPagamento.Location = new System.Drawing.Point(570, 290);
            this.lblEstadoPagamento.Name = "lblEstadoPagamento";
            this.lblEstadoPagamento.Size = new System.Drawing.Size(39, 13);
            this.lblEstadoPagamento.TabIndex = 30;
            this.lblEstadoPagamento.Text = "Estado";
            // 
            // cmbEstadoPagamento
            // 
            this.cmbEstadoPagamento.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEstadoPagamento.FormattingEnabled = true;
            this.cmbEstadoPagamento.Location = new System.Drawing.Point(665, 287);
            this.cmbEstadoPagamento.Name = "cmbEstadoPagamento";
            this.cmbEstadoPagamento.Size = new System.Drawing.Size(100, 21);
            this.cmbEstadoPagamento.TabIndex = 31;
            // 
            // btnInscrever
            // 
            this.btnInscrever.Location = new System.Drawing.Point(775, 284);
            this.btnInscrever.Name = "btnInscrever";
            this.btnInscrever.Size = new System.Drawing.Size(89, 28);
            this.btnInscrever.TabIndex = 32;
            this.btnInscrever.Text = "Inscrever";
            this.btnInscrever.UseVisualStyleBackColor = true;
            this.btnInscrever.Click += new System.EventHandler(this.btnInscrever_Click);
            // 
            // FormAlunos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.dgvAlunos);
            this.Controls.Add(this.grpAluno);
            this.Controls.Add(this.grpInscricoes);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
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
