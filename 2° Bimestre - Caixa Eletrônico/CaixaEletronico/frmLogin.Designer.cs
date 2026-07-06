namespace CaixaEletronico
{
    partial class frmLogin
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
            label1 = new Label();
            tbConta = new TextBox();
            btAcessar = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(118, 226);
            label1.Name = "label1";
            label1.Size = new Size(42, 15);
            label1.TabIndex = 0;
            label1.Text = "Conta:";
            // 
            // tbConta
            // 
            tbConta.Location = new Point(166, 223);
            tbConta.Name = "tbConta";
            tbConta.Size = new Size(169, 23);
            tbConta.TabIndex = 1;
            // 
            // btAcessar
            // 
            btAcessar.Location = new Point(190, 329);
            btAcessar.Name = "btAcessar";
            btAcessar.Size = new Size(111, 70);
            btAcessar.TabIndex = 2;
            btAcessar.Text = "Acessar";
            btAcessar.UseVisualStyleBackColor = true;
            btAcessar.Click += btAcessar_Click;
            // 
            // frmLogin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(466, 481);
            Controls.Add(btAcessar);
            Controls.Add(tbConta);
            Controls.Add(label1);
            Name = "frmLogin";
            Text = "Login do Caixa Eletrônico";
            Load += frmLogin_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox tbConta;
        private Button btAcessar;
    }
}