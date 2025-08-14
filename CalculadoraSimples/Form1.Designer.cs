namespace CalculadoraSimples {
    partial class lblResultado {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent() {
            this.lblUm = new System.Windows.Forms.Label();
            this.lblDois = new System.Windows.Forms.Label();
            this.txbNUm = new System.Windows.Forms.TextBox();
            this.txbNDois = new System.Windows.Forms.TextBox();
            this.btnCalculeite = new System.Windows.Forms.Button();
            this.cmbOperacao = new System.Windows.Forms.ComboBox();
            this.lblOperacao = new System.Windows.Forms.Label();
            this.lblResultadaofalso = new System.Windows.Forms.Label();
            this.txbResultado = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // lblUm
            // 
            this.lblUm.AutoSize = true;
            this.lblUm.Location = new System.Drawing.Point(196, 270);
            this.lblUm.Name = "lblUm";
            this.lblUm.Size = new System.Drawing.Size(64, 13);
            this.lblUm.TabIndex = 0;
            this.lblUm.Text = "NumberOne";
            // 
            // lblDois
            // 
            this.lblDois.AutoSize = true;
            this.lblDois.Location = new System.Drawing.Point(408, 270);
            this.lblDois.Name = "lblDois";
            this.lblDois.Size = new System.Drawing.Size(65, 13);
            this.lblDois.TabIndex = 1;
            this.lblDois.Text = "NumberTwo";
            // 
            // txbNUm
            // 
            this.txbNUm.Location = new System.Drawing.Point(198, 286);
            this.txbNUm.Name = "txbNUm";
            this.txbNUm.Size = new System.Drawing.Size(100, 20);
            this.txbNUm.TabIndex = 2;
            // 
            // txbNDois
            // 
            this.txbNDois.Location = new System.Drawing.Point(411, 286);
            this.txbNDois.Name = "txbNDois";
            this.txbNDois.Size = new System.Drawing.Size(100, 20);
            this.txbNDois.TabIndex = 3;
            // 
            // btnCalculeite
            // 
            this.btnCalculeite.Location = new System.Drawing.Point(304, 334);
            this.btnCalculeite.Name = "btnCalculeite";
            this.btnCalculeite.Size = new System.Drawing.Size(101, 23);
            this.btnCalculeite.TabIndex = 4;
            this.btnCalculeite.Text = "Calculate";
            this.btnCalculeite.UseVisualStyleBackColor = true;
            this.btnCalculeite.Click += new System.EventHandler(this.btnCalculeite_Click);
            // 
            // cmbOperacao
            // 
            this.cmbOperacao.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOperacao.FormattingEnabled = true;
            this.cmbOperacao.Items.AddRange(new object[] {
            "Addition",
            "subtraction",
            "Multiplication",
            "division"});
            this.cmbOperacao.Location = new System.Drawing.Point(304, 285);
            this.cmbOperacao.Name = "cmbOperacao";
            this.cmbOperacao.Size = new System.Drawing.Size(101, 21);
            this.cmbOperacao.TabIndex = 5;
            // 
            // lblOperacao
            // 
            this.lblOperacao.AutoSize = true;
            this.lblOperacao.Location = new System.Drawing.Point(310, 269);
            this.lblOperacao.Name = "lblOperacao";
            this.lblOperacao.Size = new System.Drawing.Size(53, 13);
            this.lblOperacao.TabIndex = 6;
            this.lblOperacao.Text = "Operation";
            // 
            // lblResultadaofalso
            // 
            this.lblResultadaofalso.AutoSize = true;
            this.lblResultadaofalso.Location = new System.Drawing.Point(517, 288);
            this.lblResultadaofalso.Name = "lblResultadaofalso";
            this.lblResultadaofalso.Size = new System.Drawing.Size(13, 13);
            this.lblResultadaofalso.TabIndex = 7;
            this.lblResultadaofalso.Text = "=";
            // 
            // txbResultado
            // 
            this.txbResultado.Enabled = false;
            this.txbResultado.Location = new System.Drawing.Point(547, 285);
            this.txbResultado.Name = "txbResultado";
            this.txbResultado.Size = new System.Drawing.Size(100, 20);
            this.txbResultado.TabIndex = 8;
            // 
            // lblResultado
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.ClientSize = new System.Drawing.Size(750, 624);
            this.Controls.Add(this.txbResultado);
            this.Controls.Add(this.lblResultadaofalso);
            this.Controls.Add(this.lblOperacao);
            this.Controls.Add(this.cmbOperacao);
            this.Controls.Add(this.btnCalculeite);
            this.Controls.Add(this.txbNDois);
            this.Controls.Add(this.txbNUm);
            this.Controls.Add(this.lblDois);
            this.Controls.Add(this.lblUm);
            this.Name = "lblResultado";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Calculadora";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblUm;
        private System.Windows.Forms.Label lblDois;
        private System.Windows.Forms.TextBox txbNUm;
        private System.Windows.Forms.TextBox txbNDois;
        private System.Windows.Forms.Button btnCalculeite;
        private System.Windows.Forms.ComboBox cmbOperacao;
        private System.Windows.Forms.Label lblOperacao;
        private System.Windows.Forms.Label lblResultadaofalso;
        private System.Windows.Forms.TextBox txbResultado;
    }
}

