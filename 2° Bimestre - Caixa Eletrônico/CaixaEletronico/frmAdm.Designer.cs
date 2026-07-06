namespace CaixaEletronico
{
    partial class frmAdm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAdm));
            dgvContas = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            chbEspecial = new CheckBox();
            chbStatus = new CheckBox();
            numSaldo = new NumericUpDown();
            numLimite = new NumericUpDown();
            cbxTipo = new ComboBox();
            txtNumero = new TextBox();
            btVoltar = new Button();
            btCancelar = new Button();
            btCadastrar = new Button();
            btSalvar = new Button();
            btExcluir = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvContas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numSaldo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numLimite).BeginInit();
            SuspendLayout();
            // 
            // dgvContas
            // 
            dgvContas.AllowUserToAddRows = false;
            dgvContas.AllowUserToDeleteRows = false;
            dgvContas.AllowUserToOrderColumns = true;
            dgvContas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvContas.EditMode = DataGridViewEditMode.EditProgrammatically;
            dgvContas.Location = new Point(12, 12);
            dgvContas.Name = "dgvContas";
            dgvContas.Size = new Size(292, 286);
            dgvContas.TabIndex = 0;
            dgvContas.CellClick += dgvContas_CellClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.Location = new Point(327, 51);
            label1.Name = "label1";
            label1.Size = new Size(134, 21);
            label1.TabIndex = 1;
            label1.Text = "Número da conta:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(374, 90);
            label2.Name = "label2";
            label2.Size = new Size(43, 21);
            label2.TabIndex = 2;
            label2.Text = "Tipo:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(371, 126);
            label3.Name = "label3";
            label3.Size = new Size(52, 21);
            label3.TabIndex = 3;
            label3.Text = "Saldo:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.Location = new Point(369, 163);
            label4.Name = "label4";
            label4.Size = new Size(56, 21);
            label4.TabIndex = 4;
            label4.Text = "Limite:";
            // 
            // chbEspecial
            // 
            chbEspecial.AutoSize = true;
            chbEspecial.Font = new Font("Segoe UI", 12F);
            chbEspecial.Location = new Point(470, 192);
            chbEspecial.Name = "chbEspecial";
            chbEspecial.Size = new Size(84, 25);
            chbEspecial.TabIndex = 5;
            chbEspecial.Text = "Especial";
            chbEspecial.UseVisualStyleBackColor = true;
            // 
            // chbStatus
            // 
            chbStatus.AutoSize = true;
            chbStatus.Enabled = false;
            chbStatus.Font = new Font("Segoe UI", 12F);
            chbStatus.Location = new Point(470, 213);
            chbStatus.Name = "chbStatus";
            chbStatus.Size = new Size(71, 25);
            chbStatus.TabIndex = 6;
            chbStatus.Text = "Status";
            chbStatus.UseVisualStyleBackColor = true;
            // 
            // numSaldo
            // 
            numSaldo.Enabled = false;
            numSaldo.Font = new Font("Segoe UI", 12F);
            numSaldo.Location = new Point(467, 123);
            numSaldo.Name = "numSaldo";
            numSaldo.Size = new Size(120, 29);
            numSaldo.TabIndex = 3;
            // 
            // numLimite
            // 
            numLimite.Font = new Font("Segoe UI", 12F);
            numLimite.Location = new Point(467, 160);
            numLimite.Name = "numLimite";
            numLimite.Size = new Size(120, 29);
            numLimite.TabIndex = 4;
            // 
            // cbxTipo
            // 
            cbxTipo.Font = new Font("Segoe UI", 12F);
            cbxTipo.FormattingEnabled = true;
            cbxTipo.Items.AddRange(new object[] { "Conta Corrente", "Conta Poupança" });
            cbxTipo.Location = new Point(467, 85);
            cbxTipo.Name = "cbxTipo";
            cbxTipo.Size = new Size(120, 29);
            cbxTipo.TabIndex = 2;
            // 
            // txtNumero
            // 
            txtNumero.Font = new Font("Segoe UI", 12F);
            txtNumero.Location = new Point(467, 48);
            txtNumero.Name = "txtNumero";
            txtNumero.Size = new Size(120, 29);
            txtNumero.TabIndex = 1;
            // 
            // btVoltar
            // 
            btVoltar.Font = new Font("Segoe UI", 10F);
            btVoltar.Location = new Point(12, 304);
            btVoltar.Name = "btVoltar";
            btVoltar.Size = new Size(75, 38);
            btVoltar.TabIndex = 7;
            btVoltar.Text = "&Voltar";
            btVoltar.UseVisualStyleBackColor = true;
            btVoltar.Click += btVoltar_Click;
            // 
            // btCancelar
            // 
            btCancelar.Font = new Font("Segoe UI", 10F);
            btCancelar.Location = new Point(93, 304);
            btCancelar.Name = "btCancelar";
            btCancelar.Size = new Size(75, 38);
            btCancelar.TabIndex = 8;
            btCancelar.Text = "Ca&ncelar";
            btCancelar.UseVisualStyleBackColor = true;
            btCancelar.Click += btCancelar_Click;
            // 
            // btCadastrar
            // 
            btCadastrar.Font = new Font("Segoe UI", 12F);
            btCadastrar.Location = new Point(327, 271);
            btCadastrar.Name = "btCadastrar";
            btCadastrar.Size = new Size(98, 65);
            btCadastrar.TabIndex = 9;
            btCadastrar.Text = "&Cadastrar";
            btCadastrar.UseVisualStyleBackColor = true;
            btCadastrar.Click += btCadastrar_Click;
            // 
            // btSalvar
            // 
            btSalvar.Font = new Font("Segoe UI", 12F);
            btSalvar.Location = new Point(431, 271);
            btSalvar.Name = "btSalvar";
            btSalvar.Size = new Size(98, 65);
            btSalvar.TabIndex = 10;
            btSalvar.Text = "&Salvar";
            btSalvar.UseVisualStyleBackColor = true;
            // 
            // btExcluir
            // 
            btExcluir.Font = new Font("Segoe UI", 12F);
            btExcluir.Location = new Point(536, 271);
            btExcluir.Name = "btExcluir";
            btExcluir.Size = new Size(98, 65);
            btExcluir.TabIndex = 11;
            btExcluir.Text = "E&xcluir";
            btExcluir.UseVisualStyleBackColor = true;
            btExcluir.Click += btExcluir_Click;
            // 
            // frmAdm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(648, 348);
            Controls.Add(btExcluir);
            Controls.Add(btSalvar);
            Controls.Add(btCadastrar);
            Controls.Add(btCancelar);
            Controls.Add(btVoltar);
            Controls.Add(txtNumero);
            Controls.Add(cbxTipo);
            Controls.Add(numLimite);
            Controls.Add(numSaldo);
            Controls.Add(chbStatus);
            Controls.Add(chbEspecial);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dgvContas);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmAdm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CTiBank - Painel Administrativo";
            FormClosed += frmAdm_FormClosed;
            Load += frmAdm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvContas).EndInit();
            ((System.ComponentModel.ISupportInitialize)numSaldo).EndInit();
            ((System.ComponentModel.ISupportInitialize)numLimite).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvContas;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private CheckBox chbEspecial;
        private CheckBox chbStatus;
        private NumericUpDown numSaldo;
        private NumericUpDown numLimite;
        private ComboBox cbxTipo;
        private TextBox txtNumero;
        private Button btVoltar;
        private Button btCancelar;
        private Button btCadastrar;
        private Button btSalvar;
        private Button btExcluir;
    }
}