namespace imcApp
{
    partial class imcCalc
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(imcCalc));
            numAltura = new NumericUpDown();
            numPeso = new NumericUpDown();
            lbAltura = new Label();
            lbPeso = new Label();
            lbRes = new Label();
            btCalcular = new Button();
            lbClass = new Label();
            lbShowRes = new Label();
            lbShowClass = new Label();
            pnlResultado = new Panel();
            lbResultados = new Label();
            ((System.ComponentModel.ISupportInitialize)numAltura).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numPeso).BeginInit();
            pnlResultado.SuspendLayout();
            SuspendLayout();
            // 
            // numAltura
            // 
            numAltura.DecimalPlaces = 2;
            numAltura.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            numAltura.Location = new Point(113, 57);
            numAltura.Maximum = new decimal(new int[] { 3, 0, 0, 0 });
            numAltura.Name = "numAltura";
            numAltura.Size = new Size(134, 24);
            numAltura.TabIndex = 0;
            numAltura.ValueChanged += numAltura_ValueChanged;
            // 
            // numPeso
            // 
            numPeso.DecimalPlaces = 1;
            numPeso.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            numPeso.Location = new Point(113, 27);
            numPeso.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
            numPeso.Name = "numPeso";
            numPeso.Size = new Size(134, 24);
            numPeso.TabIndex = 1;
            numPeso.ValueChanged += numPeso_ValueChanged;
            // 
            // lbAltura
            // 
            lbAltura.AutoSize = true;
            lbAltura.Location = new Point(39, 59);
            lbAltura.Name = "lbAltura";
            lbAltura.Size = new Size(68, 17);
            lbAltura.TabIndex = 2;
            lbAltura.Text = "Altura (m):";
            // 
            // lbPeso
            // 
            lbPeso.AutoSize = true;
            lbPeso.Location = new Point(47, 34);
            lbPeso.Name = "lbPeso";
            lbPeso.Size = new Size(61, 17);
            lbPeso.TabIndex = 3;
            lbPeso.Text = "Peso (Kg):";
            // 
            // lbRes
            // 
            lbRes.AutoSize = true;
            lbRes.Location = new Point(30, 54);
            lbRes.Name = "lbRes";
            lbRes.Size = new Size(65, 17);
            lbRes.TabIndex = 4;
            lbRes.Text = "Resultado:";
            // 
            // btCalcular
            // 
            btCalcular.BackColor = Color.Silver;
            btCalcular.Enabled = false;
            btCalcular.ForeColor = SystemColors.Window;
            btCalcular.Location = new Point(125, 99);
            btCalcular.Name = "btCalcular";
            btCalcular.Size = new Size(105, 26);
            btCalcular.TabIndex = 5;
            btCalcular.Text = "Calcular IMC";
            btCalcular.UseVisualStyleBackColor = false;
            btCalcular.Click += btCalcular_Click;
            // 
            // lbClass
            // 
            lbClass.AutoSize = true;
            lbClass.Location = new Point(30, 81);
            lbClass.Name = "lbClass";
            lbClass.Size = new Size(85, 17);
            lbClass.TabIndex = 6;
            lbClass.Text = "Classificação:";
            // 
            // lbShowRes
            // 
            lbShowRes.AutoSize = true;
            lbShowRes.Location = new Point(118, 54);
            lbShowRes.Name = "lbShowRes";
            lbShowRes.Size = new Size(0, 17);
            lbShowRes.TabIndex = 7;
            // 
            // lbShowClass
            // 
            lbShowClass.AutoSize = true;
            lbShowClass.Location = new Point(118, 81);
            lbShowClass.Name = "lbShowClass";
            lbShowClass.Size = new Size(0, 17);
            lbShowClass.TabIndex = 8;
            lbShowClass.Click += lbShowClass_Click;
            // 
            // pnlResultado
            // 
            pnlResultado.Controls.Add(lbResultados);
            pnlResultado.Controls.Add(lbRes);
            pnlResultado.Controls.Add(lbShowClass);
            pnlResultado.Controls.Add(lbClass);
            pnlResultado.Controls.Add(lbShowRes);
            pnlResultado.Location = new Point(11, 131);
            pnlResultado.Name = "pnlResultado";
            pnlResultado.Size = new Size(333, 116);
            pnlResultado.TabIndex = 9;
            pnlResultado.Visible = false;
            // 
            // lbResultados
            // 
            lbResultados.AutoSize = true;
            lbResultados.Location = new Point(15, 11);
            lbResultados.Name = "lbResultados";
            lbResultados.Size = new Size(307, 17);
            lbResultados.TabIndex = 9;
            lbResultados.Text = "====================Resultados====================";
            lbResultados.Visible = false;
            // 
            // imcCalc
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Pink;
            ClientSize = new Size(356, 269);
            Controls.Add(pnlResultado);
            Controls.Add(btCalcular);
            Controls.Add(lbPeso);
            Controls.Add(lbAltura);
            Controls.Add(numPeso);
            Controls.Add(numAltura);
            Font = new Font("Comic Sans MS", 9F, FontStyle.Regular, GraphicsUnit.Point);
            ForeColor = SystemColors.Window;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "imcCalc";
            Text = "Calculadora de IMC";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)numAltura).EndInit();
            ((System.ComponentModel.ISupportInitialize)numPeso).EndInit();
            pnlResultado.ResumeLayout(false);
            pnlResultado.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private NumericUpDown numAltura;
        private NumericUpDown numPeso;
        private Label lbAltura;
        private Label lbPeso;
        private Label lbRes;
        private Button btCalcular;
        private Label lbClass;
        private Label lbShowRes;
        private Label lbShowClass;
        private Panel pnlResultado;
        private Label lbResultados;
    }
}
