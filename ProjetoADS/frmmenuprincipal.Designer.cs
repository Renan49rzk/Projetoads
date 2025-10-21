namespace ProjetoADS
{
    partial class frmmenuprincipal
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
            this.btncliente = new System.Windows.Forms.Button();
            this.btnproduto = new System.Windows.Forms.Button();
            this.btnfornecedor = new System.Windows.Forms.Button();
            this.btnnotafiscal = new System.Windows.Forms.Button();
            this.btnsair = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btncliente
            // 
            this.btncliente.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.btncliente.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btncliente.Location = new System.Drawing.Point(251, 12);
            this.btncliente.Name = "btncliente";
            this.btncliente.Size = new System.Drawing.Size(238, 61);
            this.btncliente.TabIndex = 0;
            this.btncliente.Text = "Cliente";
            this.btncliente.UseVisualStyleBackColor = false;
            this.btncliente.Click += new System.EventHandler(this.btncliente_Click);
            // 
            // btnproduto
            // 
            this.btnproduto.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.btnproduto.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnproduto.Location = new System.Drawing.Point(251, 96);
            this.btnproduto.Name = "btnproduto";
            this.btnproduto.Size = new System.Drawing.Size(238, 61);
            this.btnproduto.TabIndex = 1;
            this.btnproduto.Text = "Produto";
            this.btnproduto.UseVisualStyleBackColor = false;
            this.btnproduto.Click += new System.EventHandler(this.button2_Click);
            // 
            // btnfornecedor
            // 
            this.btnfornecedor.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.btnfornecedor.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnfornecedor.Location = new System.Drawing.Point(251, 191);
            this.btnfornecedor.Name = "btnfornecedor";
            this.btnfornecedor.Size = new System.Drawing.Size(238, 61);
            this.btnfornecedor.TabIndex = 2;
            this.btnfornecedor.Text = "Fornecedor";
            this.btnfornecedor.UseVisualStyleBackColor = false;
            this.btnfornecedor.Click += new System.EventHandler(this.button3_Click);
            // 
            // btnnotafiscal
            // 
            this.btnnotafiscal.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.btnnotafiscal.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnnotafiscal.Location = new System.Drawing.Point(251, 289);
            this.btnnotafiscal.Name = "btnnotafiscal";
            this.btnnotafiscal.Size = new System.Drawing.Size(238, 61);
            this.btnnotafiscal.TabIndex = 3;
            this.btnnotafiscal.Text = "Nota fiscal";
            this.btnnotafiscal.UseVisualStyleBackColor = false;
            this.btnnotafiscal.Click += new System.EventHandler(this.button4_Click);
            // 
            // btnsair
            // 
            this.btnsair.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.btnsair.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsair.Location = new System.Drawing.Point(251, 377);
            this.btnsair.Name = "btnsair";
            this.btnsair.Size = new System.Drawing.Size(238, 61);
            this.btnsair.TabIndex = 4;
            this.btnsair.Text = "Sair";
            this.btnsair.UseVisualStyleBackColor = false;
            // 
            // frmmenuprincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1106, 567);
            this.Controls.Add(this.btnsair);
            this.Controls.Add(this.btnnotafiscal);
            this.Controls.Add(this.btnfornecedor);
            this.Controls.Add(this.btnproduto);
            this.Controls.Add(this.btncliente);
            this.Name = "frmmenuprincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmmenuprincipal";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btncliente;
        private System.Windows.Forms.Button btnproduto;
        private System.Windows.Forms.Button btnfornecedor;
        private System.Windows.Forms.Button btnnotafiscal;
        private System.Windows.Forms.Button btnsair;
    }
}