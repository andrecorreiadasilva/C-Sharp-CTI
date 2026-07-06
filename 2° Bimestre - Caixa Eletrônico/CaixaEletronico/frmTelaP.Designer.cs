namespace CaixaEletronico
{
    partial class frmTelaP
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
            btVoltar = new Button();
            btDepositar = new Button();
            btTransferir = new Button();
            btSacar = new Button();
            btVerExtrato = new Button();
            label1 = new Label();
            lbSaldo = new Label();
            SuspendLayout();
            // 
            // btVoltar
            // 
            btVoltar.Location = new Point(34, 37);
            btVoltar.Name = "btVoltar";
            btVoltar.Size = new Size(75, 23);
            btVoltar.TabIndex = 0;
            btVoltar.Text = "Voltar";
            btVoltar.UseVisualStyleBackColor = true;
            btVoltar.Click += btVoltar_Click;
            // 
            // btDepositar
            // 
            btDepositar.Location = new Point(173, 138);
            btDepositar.Name = "btDepositar";
            btDepositar.Size = new Size(180, 69);
            btDepositar.TabIndex = 1;
            btDepositar.Text = "Depositar";
            btDepositar.UseVisualStyleBackColor = true;
            btDepositar.Click += btDepositar_Click;
            // 
            // btTransferir
            // 
            btTransferir.Location = new Point(173, 313);
            btTransferir.Name = "btTransferir";
            btTransferir.Size = new Size(180, 73);
            btTransferir.TabIndex = 2;
            btTransferir.Text = "Transferir";
            btTransferir.UseVisualStyleBackColor = true;
            btTransferir.Click += btTransferir_Click;
            // 
            // btSacar
            // 
            btSacar.Location = new Point(173, 229);
            btSacar.Name = "btSacar";
            btSacar.Size = new Size(180, 66);
            btSacar.TabIndex = 3;
            btSacar.Text = "Sacar";
            btSacar.UseVisualStyleBackColor = true;
            btSacar.Click += btSacar_Click;
            // 
            // btVerExtrato
            // 
            btVerExtrato.Location = new Point(173, 401);
            btVerExtrato.Name = "btVerExtrato";
            btVerExtrato.Size = new Size(180, 67);
            btVerExtrato.TabIndex = 4;
            btVerExtrato.Text = "Ver Extrato";
            btVerExtrato.UseVisualStyleBackColor = true;
            btVerExtrato.Click += btVerExtrato_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(348, 45);
            label1.Name = "label1";
            label1.Size = new Size(45, 15);
            label1.TabIndex = 5;
            label1.Text = "Saldo:  ";
            // 
            // lbSaldo
            // 
            lbSaldo.AutoSize = true;
            lbSaldo.Location = new Point(412, 45);
            lbSaldo.Name = "lbSaldo";
            lbSaldo.Size = new Size(0, 15);
            lbSaldo.TabIndex = 6;
            lbSaldo.Click += lbSaldo_Click;
            // 
            // frmTelaP
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(545, 577);
            Controls.Add(lbSaldo);
            Controls.Add(label1);
            Controls.Add(btVerExtrato);
            Controls.Add(btSacar);
            Controls.Add(btTransferir);
            Controls.Add(btDepositar);
            Controls.Add(btVoltar);
            Name = "frmTelaP";
            Text = "Tela Principal";
            Load += frmTelaP_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btVoltar;
        private Button btDepositar;
        private Button btTransferir;
        private Button btSacar;
        private Button btVerExtrato;
        private Label label1;
        private Label lbSaldo;
    }
}