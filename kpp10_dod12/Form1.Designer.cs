namespace kpp10_dod12
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.numN = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.dgvX0 = new System.Windows.Forms.DataGridView();
            this.colX0 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtEps = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtKMax = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.dgvResult = new System.Windows.Forms.DataGridView();
            this.colStd = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMod = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnSolve = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.txtIterStd = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtIterMod = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.numN)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvX0)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResult)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(31, 23);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(168, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Оберіть розмірність СНР";
            // 
            // numN
            // 
            this.numN.Location = new System.Drawing.Point(207, 21);
            this.numN.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.numN.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numN.Minimum = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.numN.Name = "numN";
            this.numN.Size = new System.Drawing.Size(57, 22);
            this.numN.TabIndex = 1;
            this.numN.Value = new decimal(new int[] {
            3,
            0,
            0,
            0});
            this.numN.ValueChanged += new System.EventHandler(this.numN_ValueChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(31, 65);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(136, 16);
            this.label2.TabIndex = 2;
            this.label2.Text = "Початкові умови X0";
            // 
            // dgvX0
            // 
            this.dgvX0.AllowUserToAddRows = false;
            this.dgvX0.AllowUserToDeleteRows = false;
            this.dgvX0.ColumnHeadersHeight = 29;
            this.dgvX0.ColumnHeadersVisible = false;
            this.dgvX0.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colX0});
            this.dgvX0.Location = new System.Drawing.Point(35, 85);
            this.dgvX0.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvX0.Name = "dgvX0";
            this.dgvX0.RowHeadersWidth = 30;
            this.dgvX0.Size = new System.Drawing.Size(160, 185);
            this.dgvX0.TabIndex = 3;
            // 
            // colX0
            // 
            this.colX0.HeaderText = "X0";
            this.colX0.MinimumWidth = 6;
            this.colX0.Name = "colX0";
            this.colX0.Width = 80;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label3.Location = new System.Drawing.Point(240, 111);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(91, 17);
            this.label3.TabIndex = 4;
            this.label3.Text = "Параметри";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(213, 148);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(41, 16);
            this.label4.TabIndex = 5;
            this.label4.Text = "Eps =";
            // 
            // txtEps
            // 
            this.txtEps.Location = new System.Drawing.Point(267, 144);
            this.txtEps.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtEps.Name = "txtEps";
            this.txtEps.Size = new System.Drawing.Size(79, 22);
            this.txtEps.TabIndex = 6;
            this.txtEps.Text = "1e-6";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(213, 185);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(50, 16);
            this.label5.TabIndex = 7;
            this.label5.Text = "KMax =";
            // 
            // txtKMax
            // 
            this.txtKMax.Location = new System.Drawing.Point(267, 181);
            this.txtKMax.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtKMax.Name = "txtKMax";
            this.txtKMax.Size = new System.Drawing.Size(79, 22);
            this.txtKMax.TabIndex = 8;
            this.txtKMax.Text = "50";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(387, 65);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(177, 16);
            this.label6.TabIndex = 9;
            this.label6.Text = "Порівняння розв\'язків (X*)";
            // 
            // dgvResult
            // 
            this.dgvResult.AllowUserToAddRows = false;
            this.dgvResult.AllowUserToDeleteRows = false;
            this.dgvResult.ColumnHeadersHeight = 29;
            this.dgvResult.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colStd,
            this.colMod});
            this.dgvResult.Location = new System.Drawing.Point(391, 85);
            this.dgvResult.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvResult.Name = "dgvResult";
            this.dgvResult.ReadOnly = true;
            this.dgvResult.RowHeadersWidth = 30;
            this.dgvResult.Size = new System.Drawing.Size(373, 185);
            this.dgvResult.TabIndex = 10;
            // 
            // colStd
            // 
            this.colStd.HeaderText = "Стандарт.";
            this.colStd.MinimumWidth = 6;
            this.colStd.Name = "colStd";
            this.colStd.ReadOnly = true;
            this.colStd.Width = 110;
            // 
            // colMod
            // 
            this.colMod.HeaderText = "Модифік.";
            this.colMod.MinimumWidth = 6;
            this.colMod.Name = "colMod";
            this.colMod.ReadOnly = true;
            this.colMod.Width = 110;
            // 
            // btnSolve
            // 
            this.btnSolve.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnSolve.Location = new System.Drawing.Point(67, 320);
            this.btnSolve.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSolve.Name = "btnSolve";
            this.btnSolve.Size = new System.Drawing.Size(133, 37);
            this.btnSolve.TabIndex = 11;
            this.btnSolve.Text = "Розв\'язати";
            this.btnSolve.UseVisualStyleBackColor = true;
            this.btnSolve.Click += new System.EventHandler(this.btnSolve_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(213, 320);
            this.btnClear.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(133, 37);
            this.btnClear.TabIndex = 12;
            this.btnClear.Text = "Очистити";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(360, 320);
            this.btnExit.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(133, 37);
            this.btnExit.TabIndex = 13;
            this.btnExit.Text = "Завершити";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(520, 283);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(102, 16);
            this.label7.TabIndex = 14;
            this.label7.Text = "Iter (Стандарт):";
            // 
            // txtIterStd
            // 
            this.txtIterStd.Location = new System.Drawing.Point(640, 279);
            this.txtIterStd.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtIterStd.Name = "txtIterStd";
            this.txtIterStd.ReadOnly = true;
            this.txtIterStd.Size = new System.Drawing.Size(65, 22);
            this.txtIterStd.TabIndex = 15;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(520, 314);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(95, 16);
            this.label8.TabIndex = 16;
            this.label8.Text = "Iter (Модифік):";
            // 
            // txtIterMod
            // 
            this.txtIterMod.Location = new System.Drawing.Point(640, 310);
            this.txtIterMod.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtIterMod.Name = "txtIterMod";
            this.txtIterMod.ReadOnly = true;
            this.txtIterMod.Size = new System.Drawing.Size(65, 22);
            this.txtIterMod.TabIndex = 17;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 394);
            this.Controls.Add(this.txtIterMod);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.txtIterStd);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnSolve);
            this.Controls.Add(this.dgvResult);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtKMax);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtEps);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dgvX0);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.numN);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "Form1";
            this.Text = "Метод Ньютона та Модифікації";
            ((System.ComponentModel.ISupportInitialize)(this.numN)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvX0)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResult)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown numN;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dgvX0;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtEps;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtKMax;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.DataGridView dgvResult;
        private System.Windows.Forms.Button btnSolve;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtIterStd;
        private System.Windows.Forms.DataGridViewTextBoxColumn colX0;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStd;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMod;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtIterMod;
    }
}
