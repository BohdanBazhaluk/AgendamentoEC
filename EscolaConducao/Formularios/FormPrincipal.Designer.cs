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
            this.lblSessao = new System.Windows.Forms.Label();
            this.btnAlunos = new System.Windows.Forms.Button();
            this.btnAgendamentos = new System.Windows.Forms.Button();
            this.btnAulas = new System.Windows.Forms.Button();
            this.btnPagamentosExames = new System.Windows.Forms.Button();
            this.btnInstrutores = new System.Windows.Forms.Button();
            this.btnAuditoria = new System.Windows.Forms.Button();
            this.btnSair = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Location = new System.Drawing.Point(20, 16);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(190, 24);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Escola de Condução";
            // 
            // lblSessao
            // 
            this.lblSessao.AutoSize = true;
            this.lblSessao.Location = new System.Drawing.Point(24, 52);
            this.lblSessao.Name = "lblSessao";
            this.lblSessao.Size = new System.Drawing.Size(39, 13);
            this.lblSessao.TabIndex = 1;
            this.lblSessao.Text = "Sessão";
            // 
            // btnAlunos
            // 
            this.btnAlunos.Location = new System.Drawing.Point(24, 78);
            this.btnAlunos.Name = "btnAlunos";
            this.btnAlunos.Size = new System.Drawing.Size(312, 34);
            this.btnAlunos.TabIndex = 2;
            this.btnAlunos.Text = "Alunos e inscrições";
            this.btnAlunos.UseVisualStyleBackColor = true;
            this.btnAlunos.Click += new System.EventHandler(this.btnAlunos_Click);
            // 
            // btnAgendamentos
            // 
            this.btnAgendamentos.Location = new System.Drawing.Point(24, 118);
            this.btnAgendamentos.Name = "btnAgendamentos";
            this.btnAgendamentos.Size = new System.Drawing.Size(312, 34);
            this.btnAgendamentos.TabIndex = 3;
            this.btnAgendamentos.Text = "Agendamento de aulas";
            this.btnAgendamentos.UseVisualStyleBackColor = true;
            this.btnAgendamentos.Click += new System.EventHandler(this.btnAgendamentos_Click);
            // 
            // btnAulas
            // 
            this.btnAulas.Location = new System.Drawing.Point(24, 158);
            this.btnAulas.Name = "btnAulas";
            this.btnAulas.Size = new System.Drawing.Size(312, 34);
            this.btnAulas.TabIndex = 4;
            this.btnAulas.Text = "Realização de aulas";
            this.btnAulas.UseVisualStyleBackColor = true;
            this.btnAulas.Click += new System.EventHandler(this.btnAulas_Click);
            // 
            // btnPagamentosExames
            // 
            this.btnPagamentosExames.Location = new System.Drawing.Point(24, 198);
            this.btnPagamentosExames.Name = "btnPagamentosExames";
            this.btnPagamentosExames.Size = new System.Drawing.Size(312, 34);
            this.btnPagamentosExames.TabIndex = 5;
            this.btnPagamentosExames.Text = "Pagamentos e exames";
            this.btnPagamentosExames.UseVisualStyleBackColor = true;
            this.btnPagamentosExames.Click += new System.EventHandler(this.btnPagamentosExames_Click);
            // 
            // btnInstrutores
            // 
            this.btnInstrutores.Location = new System.Drawing.Point(24, 238);
            this.btnInstrutores.Name = "btnInstrutores";
            this.btnInstrutores.Size = new System.Drawing.Size(312, 34);
            this.btnInstrutores.TabIndex = 6;
            this.btnInstrutores.Text = "Instrutores";
            this.btnInstrutores.UseVisualStyleBackColor = true;
            this.btnInstrutores.Click += new System.EventHandler(this.btnInstrutores_Click);
            // 
            // btnAuditoria
            // 
            this.btnAuditoria.Location = new System.Drawing.Point(24, 278);
            this.btnAuditoria.Name = "btnAuditoria";
            this.btnAuditoria.Size = new System.Drawing.Size(312, 34);
            this.btnAuditoria.TabIndex = 7;
            this.btnAuditoria.Text = "Auditoria";
            this.btnAuditoria.UseVisualStyleBackColor = true;
            this.btnAuditoria.Click += new System.EventHandler(this.btnAuditoria_Click);
            // 
            // btnSair
            // 
            this.btnSair.Location = new System.Drawing.Point(24, 322);
            this.btnSair.Name = "btnSair";
            this.btnSair.Size = new System.Drawing.Size(312, 28);
            this.btnSair.TabIndex = 8;
            this.btnSair.Text = "Terminar sessão";
            this.btnSair.UseVisualStyleBackColor = true;
            this.btnSair.Click += new System.EventHandler(this.btnSair_Click);
            // 
            // FormPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(360, 362);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblSessao);
            this.Controls.Add(this.btnAlunos);
            this.Controls.Add(this.btnAgendamentos);
            this.Controls.Add(this.btnAulas);
            this.Controls.Add(this.btnPagamentosExames);
            this.Controls.Add(this.btnInstrutores);
            this.Controls.Add(this.btnAuditoria);
            this.Controls.Add(this.btnSair);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Escola de Condução - P1G6";
            this.Load += new System.EventHandler(this.FormPrincipal_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSessao;
        private System.Windows.Forms.Button btnAlunos;
        private System.Windows.Forms.Button btnAgendamentos;
        private System.Windows.Forms.Button btnAulas;
        private System.Windows.Forms.Button btnPagamentosExames;
        private System.Windows.Forms.Button btnInstrutores;
        private System.Windows.Forms.Button btnAuditoria;
        private System.Windows.Forms.Button btnSair;
    }
}
