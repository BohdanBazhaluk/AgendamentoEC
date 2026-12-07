namespace EscolaConducao.Formularios
{
    partial class FormLogin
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
            this.lblUtilizador = new System.Windows.Forms.Label();
            this.txtUtilizador = new System.Windows.Forms.TextBox();
            this.lblPalavraPasse = new System.Windows.Forms.Label();
            this.txtPalavraPasse = new System.Windows.Forms.TextBox();
            this.btnEntrar = new System.Windows.Forms.Button();
            this.lblEstado = new System.Windows.Forms.Label();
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
            // lblUtilizador
            // 
            this.lblUtilizador.AutoSize = true;
            this.lblUtilizador.Location = new System.Drawing.Point(24, 68);
            this.lblUtilizador.Name = "lblUtilizador";
            this.lblUtilizador.Size = new System.Drawing.Size(62, 13);
            this.lblUtilizador.TabIndex = 1;
            this.lblUtilizador.Text = "Utilizador";
            // 
            // txtUtilizador
            // 
            this.txtUtilizador.Location = new System.Drawing.Point(120, 65);
            this.txtUtilizador.MaxLength = 30;
            this.txtUtilizador.Name = "txtUtilizador";
            this.txtUtilizador.Size = new System.Drawing.Size(190, 20);
            this.txtUtilizador.TabIndex = 2;
            // 
            // lblPalavraPasse
            // 
            this.lblPalavraPasse.AutoSize = true;
            this.lblPalavraPasse.Location = new System.Drawing.Point(24, 98);
            this.lblPalavraPasse.Name = "lblPalavraPasse";
            this.lblPalavraPasse.Size = new System.Drawing.Size(78, 13);
            this.lblPalavraPasse.TabIndex = 3;
            this.lblPalavraPasse.Text = "Palavra-passe";
            // 
            // txtPalavraPasse
            // 
            this.txtPalavraPasse.Location = new System.Drawing.Point(120, 95);
            this.txtPalavraPasse.MaxLength = 100;
            this.txtPalavraPasse.Name = "txtPalavraPasse";
            this.txtPalavraPasse.Size = new System.Drawing.Size(190, 20);
            this.txtPalavraPasse.TabIndex = 4;
            this.txtPalavraPasse.UseSystemPasswordChar = true;
            // 
            // btnEntrar
            // 
            this.btnEntrar.Enabled = false;
            this.btnEntrar.Location = new System.Drawing.Point(120, 130);
            this.btnEntrar.Name = "btnEntrar";
            this.btnEntrar.Size = new System.Drawing.Size(190, 30);
            this.btnEntrar.TabIndex = 5;
            this.btnEntrar.Text = "Entrar";
            this.btnEntrar.UseVisualStyleBackColor = true;
            this.btnEntrar.Click += new System.EventHandler(this.btnEntrar_Click);
            // 
            // lblEstado
            // 
            this.lblEstado.AutoSize = true;
            this.lblEstado.Location = new System.Drawing.Point(24, 178);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(151, 13);
            this.lblEstado.TabIndex = 6;
            this.lblEstado.Text = "A ligar à base de dados...";
            // 
            // FormLogin
            // 
            this.AcceptButton = this.btnEntrar;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(340, 210);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblUtilizador);
            this.Controls.Add(this.txtUtilizador);
            this.Controls.Add(this.lblPalavraPasse);
            this.Controls.Add(this.txtPalavraPasse);
            this.Controls.Add(this.btnEntrar);
            this.Controls.Add(this.lblEstado);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Escola de Condução - Entrar";
            this.Shown += new System.EventHandler(this.FormLogin_Shown);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblUtilizador;
        private System.Windows.Forms.TextBox txtUtilizador;
        private System.Windows.Forms.Label lblPalavraPasse;
        private System.Windows.Forms.TextBox txtPalavraPasse;
        private System.Windows.Forms.Button btnEntrar;
        private System.Windows.Forms.Label lblEstado;
    }
}
