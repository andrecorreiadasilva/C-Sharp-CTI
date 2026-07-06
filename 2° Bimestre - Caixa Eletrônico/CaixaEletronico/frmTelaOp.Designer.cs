namespace CaixaEletronico
{
    partial class frmTelaOp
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
            lbTipo = new Label();
            label2 = new Label();
            numValor = new NumericUpDown();
            btRealizar = new Button();
            pnlTransf = new Panel();
            txtContaTransf = new TextBox();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)numValor).BeginInit();
            pnlTransf.SuspendLayout();
            SuspendLayout();
            // 
            // lbTipo
            // 
            lbTipo.AutoSize = true;
            lbTipo.Location = new Point(164, 44);
            lbTipo.Name = "lbTipo";
            lbTipo.Size = new Size(0, 15);
            lbTipo.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(56, 141);
            label2.Name = "label2";
            label2.Size = new Size(39, 15);
            label2.TabIndex = 1;
            label2.Text = "Valor: ";
            // 
            // numValor
            // 
            numValor.DecimalPlaces = 2;
            numValor.Increment = new decimal(new int[] { 1, 0, 0, 131072 });
            numValor.Location = new Point(101, 139);
            numValor.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numValor.Name = "numValor";
            numValor.Size = new Size(169, 23);
            numValor.TabIndex = 2;
            // 
            // btRealizar
            // 
            btRealizar.Location = new Point(130, 177);
            btRealizar.Name = "btRealizar";
            btRealizar.Size = new Size(104, 46);
            btRealizar.TabIndex = 3;
            btRealizar.Text = "Realizar";
            btRealizar.UseVisualStyleBackColor = true;
            btRealizar.Click += btRealizar_Click;
            // 
            // pnlTransf
            // 
            pnlTransf.Controls.Add(txtContaTransf);
            pnlTransf.Controls.Add(label1);
            pnlTransf.Location = new Point(12, 68);
            pnlTransf.Name = "pnlTransf";
            pnlTransf.Size = new Size(305, 65);
            pnlTransf.TabIndex = 4;
            pnlTransf.Visible = false;
            // 
            // txtContaTransf
            // 
            txtContaTransf.Location = new Point(110, 24);
            txtContaTransf.Name = "txtContaTransf";
            txtContaTransf.Size = new Size(148, 23);
            txtContaTransf.TabIndex = 1;
            txtContaTransf.TextChanged += txtContaTransf_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(3, 27);
            label1.Name = "label1";
            label1.Size = new Size(101, 15);
            label1.TabIndex = 0;
            label1.Text = "Conta a transferir:";
            // 
            // frmTelaOp
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(329, 267);
            Controls.Add(pnlTransf);
            Controls.Add(btRealizar);
            Controls.Add(numValor);
            Controls.Add(label2);
            Controls.Add(lbTipo);
            Name = "frmTelaOp";
            Text = "Tela de Operação";
            Load += frmTelaOp_Load;
            ((System.ComponentModel.ISupportInitialize)numValor).EndInit();
            pnlTransf.ResumeLayout(false);
            pnlTransf.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbTipo;
        private Label label2;
        private NumericUpDown numValor;
        private Button btRealizar;
        private Panel pnlTransf;
        private TextBox txtContaTransf;
        private Label label1;
    }
}