namespace EscolaConducao.Formularios
{
    partial class FormPrincipal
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
            this.lblTitulo = new System.Windows.Forms.Label();
            this.btnAlunos = new System.Windows.Forms.Button();
            this.btnAgendamentos = new System.Windows.Forms.Button();
            this.btnAulas = new System.Windows.Forms.Button();
            this.btnPagamentosExames = new System.Windows.Forms.Button();
            this.lblLigacao = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.Location = new System.Drawing.Point(20, 18);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(190, 24);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Escola de Condução";
            // 
            // btnAlunos
            // 
            this.btnAlunos.Enabled = false;
            this.btnAlunos.Location = new System.Drawing.Point(24, 60);
            this.btnAlunos.Name = "btnAlunos";
            this.btnAlunos.Size = new System.Drawing.Size(312, 34);
            this.btnAlunos.TabIndex = 1;
            this.btnAlunos.Text = "Alunos e inscrições";
            this.btnAlunos.UseVisualStyleBackColor = true;
            this.btnAlunos.Click += new System.EventHandler(this.btnAlunos_Click);
            // 
            // btnAgendamentos
            // 
            this.btnAgendamentos.Enabled = false;
            this.btnAgendamentos.Location = new System.Drawing.Point(24, 100);
            this.btnAgendamentos.Name = "btnAgendamentos";
            this.btnAgendamentos.Size = new System.Drawing.Size(312, 34);
            this.btnAgendamentos.TabIndex = 2;
            this.btnAgendamentos.Text = "Agendamento de aulas";
            this.btnAgendamentos.UseVisualStyleBackColor = true;
            this.btnAgendamentos.Click += new System.EventHandler(this.btnAgendamentos_Click);
            // 
            // btnAulas
            // 
            this.btnAulas.Enabled = false;
            this.btnAulas.Location = new System.Drawing.Point(24, 140);
            this.btnAulas.Name = "btnAulas";
            this.btnAulas.Size = new System.Drawing.Size(312, 34);
            this.btnAulas.TabIndex = 3;
            this.btnAulas.Text = "Realização de aulas";
            this.btnAulas.UseVisualStyleBackColor = true;
            this.btnAulas.Click += new System.EventHandler(this.btnAulas_Click);
            // 
            // btnPagamentosExames
            // 
            this.btnPagamentosExames.Enabled = false;
            this.btnPagamentosExames.Location = new System.Drawing.Point(24, 180);
            this.btnPagamentosExames.Name = "btnPagamentosExames";
            this.btnPagamentosExames.Size = new System.Drawing.Size(312, 34);
            this.btnPagamentosExames.TabIndex = 4;
            this.btnPagamentosExames.Text = "Pagamentos e exames";
            this.btnPagamentosExames.UseVisualStyleBackColor = true;
            this.btnPagamentosExames.Click += new System.EventHandler(this.btnPagamentosExames_Click);
            // 
            // lblLigacao
            // 
            this.lblLigacao.AutoSize = true;
            this.lblLigacao.Location = new System.Drawing.Point(24, 226);
            this.lblLigacao.Name = "lblLigacao";
            this.lblLigacao.Size = new System.Drawing.Size(151, 13);
            this.lblLigacao.TabIndex = 5;
            this.lblLigacao.Text = "A ligar à base de dados...";
            // 
            // FormPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(360, 252);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.btnAlunos);
            this.Controls.Add(this.btnAgendamentos);
            this.Controls.Add(this.btnAulas);
            this.Controls.Add(this.btnPagamentosExames);
            this.Controls.Add(this.lblLigacao);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Escola de Condução - P1G6";
            this.Shown += new System.EventHandler(this.FormPrincipal_Shown);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Button btnAlunos;
        private System.Windows.Forms.Button btnAgendamentos;
        private System.Windows.Forms.Button btnAulas;
        private System.Windows.Forms.Button btnPagamentosExames;
        private System.Windows.Forms.Label lblLigacao;
    }
}
