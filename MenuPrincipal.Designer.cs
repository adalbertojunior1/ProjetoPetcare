namespace ProjetoPetcare
{
    partial class frmMenuPrincipal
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
            this.LblUsuario = new System.Windows.Forms.Label();
            this.btnCadastroCliente = new System.Windows.Forms.Button();
            this.btnCadastroAnimal = new System.Windows.Forms.Button();
            this.btnCadastroVeterianario = new System.Windows.Forms.Button();
            this.btnProdutos = new System.Windows.Forms.Button();
            this.btnSair = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // LblUsuario
            // 
            this.LblUsuario.AutoSize = true;
            this.LblUsuario.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblUsuario.Location = new System.Drawing.Point(465, 97);
            this.LblUsuario.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.LblUsuario.Name = "LblUsuario";
            this.LblUsuario.Size = new System.Drawing.Size(77, 20);
            this.LblUsuario.TabIndex = 5;
            this.LblUsuario.Text = "PetCare";
            // 
            // btnCadastroCliente
            // 
            this.btnCadastroCliente.BackColor = System.Drawing.Color.LightSlateGray;
            this.btnCadastroCliente.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCadastroCliente.Location = new System.Drawing.Point(363, 138);
            this.btnCadastroCliente.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnCadastroCliente.Name = "btnCadastroCliente";
            this.btnCadastroCliente.Size = new System.Drawing.Size(299, 59);
            this.btnCadastroCliente.TabIndex = 6;
            this.btnCadastroCliente.Text = "Cadastro Cliente";
            this.btnCadastroCliente.UseVisualStyleBackColor = false;
            this.btnCadastroCliente.Click += new System.EventHandler(this.btnCadastroCliente_Click);
            // 
            // btnCadastroAnimal
            // 
            this.btnCadastroAnimal.BackColor = System.Drawing.Color.LightSlateGray;
            this.btnCadastroAnimal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCadastroAnimal.Location = new System.Drawing.Point(363, 204);
            this.btnCadastroAnimal.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnCadastroAnimal.Name = "btnCadastroAnimal";
            this.btnCadastroAnimal.Size = new System.Drawing.Size(299, 59);
            this.btnCadastroAnimal.TabIndex = 7;
            this.btnCadastroAnimal.Text = "Cadastro Animal";
            this.btnCadastroAnimal.UseVisualStyleBackColor = false;
            this.btnCadastroAnimal.Click += new System.EventHandler(this.btnCadastroAnimal_Click);
            // 
            // btnCadastroVeterianario
            // 
            this.btnCadastroVeterianario.BackColor = System.Drawing.Color.LightSlateGray;
            this.btnCadastroVeterianario.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCadastroVeterianario.Location = new System.Drawing.Point(363, 271);
            this.btnCadastroVeterianario.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnCadastroVeterianario.Name = "btnCadastroVeterianario";
            this.btnCadastroVeterianario.Size = new System.Drawing.Size(299, 59);
            this.btnCadastroVeterianario.TabIndex = 8;
            this.btnCadastroVeterianario.Text = "Cadastro Veterinario";
            this.btnCadastroVeterianario.UseVisualStyleBackColor = false;
            this.btnCadastroVeterianario.Click += new System.EventHandler(this.btnCadastroVeterianario_Click);
            // 
            // btnProdutos
            // 
            this.btnProdutos.BackColor = System.Drawing.Color.LightSlateGray;
            this.btnProdutos.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnProdutos.Location = new System.Drawing.Point(363, 337);
            this.btnProdutos.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnProdutos.Name = "btnProdutos";
            this.btnProdutos.Size = new System.Drawing.Size(299, 59);
            this.btnProdutos.TabIndex = 9;
            this.btnProdutos.Text = "Produtos";
            this.btnProdutos.UseVisualStyleBackColor = false;
            // 
            // btnSair
            // 
            this.btnSair.BackColor = System.Drawing.Color.LightSlateGray;
            this.btnSair.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSair.Location = new System.Drawing.Point(363, 404);
            this.btnSair.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSair.Name = "btnSair";
            this.btnSair.Size = new System.Drawing.Size(299, 59);
            this.btnSair.TabIndex = 10;
            this.btnSair.Text = "Sair";
            this.btnSair.UseVisualStyleBackColor = false;
            this.btnSair.Click += new System.EventHandler(this.btnSair_Click);
            // 
            // frmMenuPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1067, 554);
            this.Controls.Add(this.btnSair);
            this.Controls.Add(this.btnProdutos);
            this.Controls.Add(this.btnCadastroVeterianario);
            this.Controls.Add(this.btnCadastroAnimal);
            this.Controls.Add(this.btnCadastroCliente);
            this.Controls.Add(this.LblUsuario);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "frmMenuPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MenuPrincipal";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label LblUsuario;
        private System.Windows.Forms.Button btnCadastroCliente;
        private System.Windows.Forms.Button btnCadastroAnimal;
        private System.Windows.Forms.Button btnCadastroVeterianario;
        private System.Windows.Forms.Button btnProdutos;
        private System.Windows.Forms.Button btnSair;
    }
}