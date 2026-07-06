namespace fisicaapp2._0top
{
    partial class FisicaApp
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
            flowLayoutPanel1 = new FlowLayoutPanel();
            rbVM = new RadioButton();
            rbAcel = new RadioButton();
            rbMU = new RadioButton();
            rbTorr = new RadioButton();
            lblEntrada1 = new Label();
            lblEntrada2 = new Label();
            lblEntrada3 = new Label();
            numEntrada1 = new NumericUpDown();
            numEntrada2 = new NumericUpDown();
            numEntrada3 = new NumericUpDown();
            btCalcular = new Button();
            label1 = new Label();
            lblRes = new Label();
            flowLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numEntrada1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numEntrada2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numEntrada3).BeginInit();
            SuspendLayout();
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(rbVM);
            flowLayoutPanel1.Controls.Add(rbAcel);
            flowLayoutPanel1.Controls.Add(rbMU);
            flowLayoutPanel1.Controls.Add(rbTorr);
            flowLayoutPanel1.Location = new Point(95, 30);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(437, 26);
            flowLayoutPanel1.TabIndex = 1;
            // 
            // rbVM
            // 
            rbVM.AutoSize = true;
            rbVM.Location = new Point(3, 3);
            rbVM.Name = "rbVM";
            rbVM.Size = new Size(118, 19);
            rbVM.TabIndex = 0;
            rbVM.TabStop = true;
            rbVM.Text = "Velocidade Média";
            rbVM.UseVisualStyleBackColor = true;
            rbVM.Click += rbVM_Click;
            // 
            // rbAcel
            // 
            rbAcel.AutoSize = true;
            rbAcel.Location = new Point(127, 3);
            rbAcel.Name = "rbAcel";
            rbAcel.Size = new Size(83, 19);
            rbAcel.TabIndex = 1;
            rbAcel.TabStop = true;
            rbAcel.Text = "Aceleração";
            rbAcel.UseVisualStyleBackColor = true;
            rbAcel.Click += rbAcel_Click;
            // 
            // rbMU
            // 
            rbMU.AutoSize = true;
            rbMU.Location = new Point(216, 3);
            rbMU.Name = "rbMU";
            rbMU.Size = new Size(140, 19);
            rbMU.TabIndex = 2;
            rbMU.TabStop = true;
            rbMU.Text = "Movimento Uniforme";
            rbMU.UseVisualStyleBackColor = true;
            rbMU.Click += rbMU_Click;
            // 
            // rbTorr
            // 
            rbTorr.AutoSize = true;
            rbTorr.Location = new Point(362, 3);
            rbTorr.Name = "rbTorr";
            rbTorr.Size = new Size(69, 19);
            rbTorr.TabIndex = 3;
            rbTorr.TabStop = true;
            rbTorr.Text = "Torricelli";
            rbTorr.UseVisualStyleBackColor = true;
            rbTorr.Click += rbTorr_Click;
            // 
            // lblEntrada1
            // 
            lblEntrada1.AutoSize = true;
            lblEntrada1.Location = new Point(115, 111);
            lblEntrada1.Name = "lblEntrada1";
            lblEntrada1.Size = new Size(47, 15);
            lblEntrada1.TabIndex = 0;
            lblEntrada1.Text = "Espaço:";
            // 
            // lblEntrada2
            // 
            lblEntrada2.AutoSize = true;
            lblEntrada2.Location = new Point(115, 158);
            lblEntrada2.Name = "lblEntrada2";
            lblEntrada2.Size = new Size(46, 15);
            lblEntrada2.TabIndex = 1;
            lblEntrada2.Text = "Tempo:";
            // 
            // lblEntrada3
            // 
            lblEntrada3.AutoSize = true;
            lblEntrada3.Location = new Point(115, 204);
            lblEntrada3.Name = "lblEntrada3";
            lblEntrada3.Size = new Size(38, 15);
            lblEntrada3.TabIndex = 2;
            lblEntrada3.Text = "label3";
            lblEntrada3.Visible = false;
            // 
            // numEntrada1
            // 
            numEntrada1.DecimalPlaces = 1;
            numEntrada1.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            numEntrada1.Location = new Point(268, 109);
            numEntrada1.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numEntrada1.Minimum = new decimal(new int[] { 10000, 0, 0, int.MinValue });
            numEntrada1.Name = "numEntrada1";
            numEntrada1.Size = new Size(120, 23);
            numEntrada1.TabIndex = 3;
            // 
            // numEntrada2
            // 
            numEntrada2.DecimalPlaces = 1;
            numEntrada2.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            numEntrada2.Location = new Point(268, 156);
            numEntrada2.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numEntrada2.Name = "numEntrada2";
            numEntrada2.Size = new Size(120, 23);
            numEntrada2.TabIndex = 4;
            numEntrada2.ValueChanged += numEntrada2_ValueChanged;
            // 
            // numEntrada3
            // 
            numEntrada3.DecimalPlaces = 1;
            numEntrada3.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            numEntrada3.Location = new Point(268, 202);
            numEntrada3.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numEntrada3.Name = "numEntrada3";
            numEntrada3.Size = new Size(120, 23);
            numEntrada3.TabIndex = 5;
            numEntrada3.Visible = false;
            // 
            // btCalcular
            // 
            btCalcular.Enabled = false;
            btCalcular.Location = new Point(259, 259);
            btCalcular.Name = "btCalcular";
            btCalcular.Size = new Size(75, 23);
            btCalcular.TabIndex = 6;
            btCalcular.Text = "Calcular";
            btCalcular.UseVisualStyleBackColor = true;
            btCalcular.Click += btCalcular_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(162, 302);
            label1.Name = "label1";
            label1.Size = new Size(62, 15);
            label1.TabIndex = 2;
            label1.Text = "Resultado:";
            // 
            // lblRes
            // 
            lblRes.AutoSize = true;
            lblRes.Location = new Point(295, 302);
            lblRes.Name = "lblRes";
            lblRes.Size = new Size(0, 15);
            lblRes.TabIndex = 7;
            // 
            // FisicaApp
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(617, 349);
            Controls.Add(lblRes);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(label1);
            Controls.Add(btCalcular);
            Controls.Add(numEntrada3);
            Controls.Add(lblEntrada1);
            Controls.Add(numEntrada2);
            Controls.Add(lblEntrada2);
            Controls.Add(numEntrada1);
            Controls.Add(lblEntrada3);
            Name = "FisicaApp";
            Text = "FisicaApp 2.0 - Top";
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numEntrada1).EndInit();
            ((System.ComponentModel.ISupportInitialize)numEntrada2).EndInit();
            ((System.ComponentModel.ISupportInitialize)numEntrada3).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private FlowLayoutPanel flowLayoutPanel1;
        private RadioButton rbVM;
        private RadioButton rbAcel;
        private RadioButton rbMU;
        private RadioButton rbTorr;
        private Label lblEntrada1;
        private Label lblEntrada2;
        private Label lblEntrada3;
        private NumericUpDown numEntrada1;
        private NumericUpDown numEntrada2;
        private NumericUpDown numEntrada3;
        private Button btCalcular;
        private Label label1;
        private Label lblRes;
    }
}
