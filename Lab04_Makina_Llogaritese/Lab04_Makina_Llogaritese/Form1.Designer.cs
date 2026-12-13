namespace Lab04_Makina_Llogaritese
{
    partial class Form1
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
            pnlKalkulator = new Panel();
            btnEquals = new Button();
            btnDecimal = new Button();
            btnSign = new Button();
            btnDigit0 = new Button();
            btnDivide = new Button();
            btnMultiply = new Button();
            btnDigit3 = new Button();
            btnDigit2 = new Button();
            btnDigit1 = new Button();
            btnSubtract = new Button();
            btnAdd = new Button();
            btnDigit6 = new Button();
            btnDigit5 = new Button();
            btnDigit4 = new Button();
            btnClearEntry = new Button();
            btnBackspace = new Button();
            btnDigit9 = new Button();
            btnDigit8 = new Button();
            btnDigit7 = new Button();
            btnClear = new Button();
            btnReciprocal = new Button();
            btnSquare = new Button();
            btnSquareRoot = new Button();
            btnPercent = new Button();
            lblMemoria = new Label();
            btnMR = new Button();
            btnMPlus = new Button();
            btnMMinus = new Button();
            btnMC = new Button();
            txtRezultati = new TextBox();
            lblShprehja = new Label();
            pnlHistoria = new Panel();
            btnPastroHistorikun = new Button();
            lstHistoria = new ListBox();
            label1lblTitulliHistorikut = new Label();
            pnlKalkulator.SuspendLayout();
            pnlHistoria.SuspendLayout();
            SuspendLayout();
            // 
            // pnlKalkulator
            // 
            pnlKalkulator.Controls.Add(btnEquals);
            pnlKalkulator.Controls.Add(btnDecimal);
            pnlKalkulator.Controls.Add(btnSign);
            pnlKalkulator.Controls.Add(btnDigit0);
            pnlKalkulator.Controls.Add(btnDivide);
            pnlKalkulator.Controls.Add(btnMultiply);
            pnlKalkulator.Controls.Add(btnDigit3);
            pnlKalkulator.Controls.Add(btnDigit2);
            pnlKalkulator.Controls.Add(btnDigit1);
            pnlKalkulator.Controls.Add(btnSubtract);
            pnlKalkulator.Controls.Add(btnAdd);
            pnlKalkulator.Controls.Add(btnDigit6);
            pnlKalkulator.Controls.Add(btnDigit5);
            pnlKalkulator.Controls.Add(btnDigit4);
            pnlKalkulator.Controls.Add(btnClearEntry);
            pnlKalkulator.Controls.Add(btnBackspace);
            pnlKalkulator.Controls.Add(btnDigit9);
            pnlKalkulator.Controls.Add(btnDigit8);
            pnlKalkulator.Controls.Add(btnDigit7);
            pnlKalkulator.Controls.Add(btnClear);
            pnlKalkulator.Controls.Add(btnReciprocal);
            pnlKalkulator.Controls.Add(btnSquare);
            pnlKalkulator.Controls.Add(btnSquareRoot);
            pnlKalkulator.Controls.Add(btnPercent);
            pnlKalkulator.Controls.Add(lblMemoria);
            pnlKalkulator.Controls.Add(btnMR);
            pnlKalkulator.Controls.Add(btnMPlus);
            pnlKalkulator.Controls.Add(btnMMinus);
            pnlKalkulator.Controls.Add(btnMC);
            pnlKalkulator.Controls.Add(txtRezultati);
            pnlKalkulator.Controls.Add(lblShprehja);
            pnlKalkulator.Location = new Point(12, 12);
            pnlKalkulator.Name = "pnlKalkulator";
            pnlKalkulator.Size = new Size(347, 387);
            pnlKalkulator.TabIndex = 0;
            pnlKalkulator.Paint += pnlKalkulator_Paint;
            // 
            // btnEquals
            // 
            btnEquals.BackColor = Color.LavenderBlush;
            btnEquals.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnEquals.Location = new Point(258, 297);
            btnEquals.Name = "btnEquals";
            btnEquals.Size = new Size(49, 23);
            btnEquals.TabIndex = 31;
            btnEquals.Text = "=";
            btnEquals.UseVisualStyleBackColor = false;
            btnEquals.Click += btnEquals_Click;
            // 
            // btnDecimal
            // 
            btnDecimal.BackColor = Color.LavenderBlush;
            btnDecimal.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnDecimal.Location = new Point(203, 297);
            btnDecimal.Name = "btnDecimal";
            btnDecimal.Size = new Size(49, 23);
            btnDecimal.TabIndex = 30;
            btnDecimal.Text = ",";
            btnDecimal.UseVisualStyleBackColor = false;
            btnDecimal.Click += btnDecimal_Click;
            // 
            // btnSign
            // 
            btnSign.BackColor = Color.LavenderBlush;
            btnSign.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnSign.Location = new Point(148, 297);
            btnSign.Name = "btnSign";
            btnSign.Size = new Size(49, 23);
            btnSign.TabIndex = 29;
            btnSign.Text = "±";
            btnSign.UseVisualStyleBackColor = false;
            btnSign.Click += btnSign_Click;
            // 
            // btnDigit0
            // 
            btnDigit0.BackColor = Color.LavenderBlush;
            btnDigit0.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnDigit0.Location = new Point(39, 297);
            btnDigit0.Name = "btnDigit0";
            btnDigit0.Size = new Size(103, 23);
            btnDigit0.TabIndex = 28;
            btnDigit0.Tag = "0";
            btnDigit0.Text = "0";
            btnDigit0.UseVisualStyleBackColor = false;
            btnDigit0.Click += btnDigit0_Click;
            // 
            // btnDivide
            // 
            btnDivide.BackColor = Color.LavenderBlush;
            btnDivide.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnDivide.Location = new Point(259, 258);
            btnDivide.Name = "btnDivide";
            btnDivide.Size = new Size(49, 23);
            btnDivide.TabIndex = 26;
            btnDivide.Text = "÷";
            btnDivide.UseVisualStyleBackColor = false;
            btnDivide.Click += btnDivide_Click;
            // 
            // btnMultiply
            // 
            btnMultiply.BackColor = Color.LavenderBlush;
            btnMultiply.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnMultiply.Location = new Point(204, 258);
            btnMultiply.Name = "btnMultiply";
            btnMultiply.Size = new Size(49, 23);
            btnMultiply.TabIndex = 25;
            btnMultiply.Text = "×";
            btnMultiply.UseVisualStyleBackColor = false;
            btnMultiply.Click += btnMultiply_Click;
            // 
            // btnDigit3
            // 
            btnDigit3.BackColor = Color.LavenderBlush;
            btnDigit3.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnDigit3.Location = new Point(149, 258);
            btnDigit3.Name = "btnDigit3";
            btnDigit3.Size = new Size(49, 23);
            btnDigit3.TabIndex = 24;
            btnDigit3.Tag = "3";
            btnDigit3.Text = "3";
            btnDigit3.UseVisualStyleBackColor = false;
            btnDigit3.Click += btnDigit0_Click;
            // 
            // btnDigit2
            // 
            btnDigit2.BackColor = Color.LavenderBlush;
            btnDigit2.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnDigit2.Location = new Point(94, 258);
            btnDigit2.Name = "btnDigit2";
            btnDigit2.Size = new Size(49, 23);
            btnDigit2.TabIndex = 23;
            btnDigit2.Tag = "2";
            btnDigit2.Text = "2";
            btnDigit2.UseVisualStyleBackColor = false;
            btnDigit2.Click += btnDigit0_Click;
            // 
            // btnDigit1
            // 
            btnDigit1.BackColor = Color.LavenderBlush;
            btnDigit1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnDigit1.Location = new Point(39, 258);
            btnDigit1.Name = "btnDigit1";
            btnDigit1.Size = new Size(49, 23);
            btnDigit1.TabIndex = 22;
            btnDigit1.Tag = "1";
            btnDigit1.Text = "1";
            btnDigit1.UseVisualStyleBackColor = false;
            btnDigit1.Click += btnDigit0_Click;
            // 
            // btnSubtract
            // 
            btnSubtract.BackColor = Color.LavenderBlush;
            btnSubtract.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnSubtract.Location = new Point(259, 220);
            btnSubtract.Name = "btnSubtract";
            btnSubtract.Size = new Size(49, 23);
            btnSubtract.TabIndex = 21;
            btnSubtract.Text = "-";
            btnSubtract.UseVisualStyleBackColor = false;
            btnSubtract.Click += btnSubtract_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.LavenderBlush;
            btnAdd.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnAdd.Location = new Point(204, 220);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(49, 23);
            btnAdd.TabIndex = 20;
            btnAdd.Text = "+";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnDigit6
            // 
            btnDigit6.BackColor = Color.LavenderBlush;
            btnDigit6.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnDigit6.Location = new Point(149, 220);
            btnDigit6.Name = "btnDigit6";
            btnDigit6.Size = new Size(49, 23);
            btnDigit6.TabIndex = 19;
            btnDigit6.Tag = "6";
            btnDigit6.Text = "6";
            btnDigit6.UseVisualStyleBackColor = false;
            btnDigit6.Click += btnDigit0_Click;
            // 
            // btnDigit5
            // 
            btnDigit5.BackColor = Color.LavenderBlush;
            btnDigit5.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnDigit5.Location = new Point(94, 220);
            btnDigit5.Name = "btnDigit5";
            btnDigit5.Size = new Size(49, 23);
            btnDigit5.TabIndex = 18;
            btnDigit5.Tag = "5";
            btnDigit5.Text = "5";
            btnDigit5.UseVisualStyleBackColor = false;
            btnDigit5.Click += btnDigit0_Click;
            // 
            // btnDigit4
            // 
            btnDigit4.BackColor = Color.LavenderBlush;
            btnDigit4.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnDigit4.Location = new Point(39, 220);
            btnDigit4.Name = "btnDigit4";
            btnDigit4.Size = new Size(49, 23);
            btnDigit4.TabIndex = 17;
            btnDigit4.Tag = "4";
            btnDigit4.Text = "4";
            btnDigit4.UseVisualStyleBackColor = false;
            btnDigit4.Click += btnDigit0_Click;
            // 
            // btnClearEntry
            // 
            btnClearEntry.BackColor = Color.LavenderBlush;
            btnClearEntry.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnClearEntry.Location = new Point(259, 182);
            btnClearEntry.Name = "btnClearEntry";
            btnClearEntry.Size = new Size(49, 23);
            btnClearEntry.TabIndex = 16;
            btnClearEntry.Text = "CE";
            btnClearEntry.UseVisualStyleBackColor = false;
            btnClearEntry.Click += btnClearEntry_Click;
            // 
            // btnBackspace
            // 
            btnBackspace.BackColor = Color.LavenderBlush;
            btnBackspace.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnBackspace.Location = new Point(204, 182);
            btnBackspace.Name = "btnBackspace";
            btnBackspace.Size = new Size(49, 23);
            btnBackspace.TabIndex = 15;
            btnBackspace.Text = "⌫";
            btnBackspace.UseVisualStyleBackColor = false;
            btnBackspace.Click += btnBackspace_Click;
            // 
            // btnDigit9
            // 
            btnDigit9.BackColor = Color.LavenderBlush;
            btnDigit9.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnDigit9.Location = new Point(149, 182);
            btnDigit9.Name = "btnDigit9";
            btnDigit9.Size = new Size(49, 23);
            btnDigit9.TabIndex = 14;
            btnDigit9.Tag = "9";
            btnDigit9.Text = "9";
            btnDigit9.UseVisualStyleBackColor = false;
            btnDigit9.Click += btnDigit0_Click;
            // 
            // btnDigit8
            // 
            btnDigit8.BackColor = Color.LavenderBlush;
            btnDigit8.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnDigit8.Location = new Point(94, 182);
            btnDigit8.Name = "btnDigit8";
            btnDigit8.Size = new Size(49, 23);
            btnDigit8.TabIndex = 13;
            btnDigit8.Tag = "8";
            btnDigit8.Text = "8";
            btnDigit8.UseVisualStyleBackColor = false;
            btnDigit8.Click += btnDigit0_Click;
            // 
            // btnDigit7
            // 
            btnDigit7.BackColor = Color.LavenderBlush;
            btnDigit7.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnDigit7.Location = new Point(39, 182);
            btnDigit7.Name = "btnDigit7";
            btnDigit7.Size = new Size(49, 23);
            btnDigit7.TabIndex = 12;
            btnDigit7.Tag = "7";
            btnDigit7.Text = "7";
            btnDigit7.UseVisualStyleBackColor = false;
            btnDigit7.Click += btnDigit0_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.LavenderBlush;
            btnClear.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnClear.Location = new Point(258, 147);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(49, 23);
            btnClear.TabIndex = 11;
            btnClear.Text = "C";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnReciprocal
            // 
            btnReciprocal.BackColor = Color.LavenderBlush;
            btnReciprocal.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnReciprocal.Location = new Point(203, 147);
            btnReciprocal.Name = "btnReciprocal";
            btnReciprocal.Size = new Size(49, 23);
            btnReciprocal.TabIndex = 10;
            btnReciprocal.Text = "1/x";
            btnReciprocal.UseVisualStyleBackColor = false;
            btnReciprocal.Click += btnReciprocal_Click;
            // 
            // btnSquare
            // 
            btnSquare.BackColor = Color.LavenderBlush;
            btnSquare.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnSquare.Location = new Point(148, 147);
            btnSquare.Name = "btnSquare";
            btnSquare.Size = new Size(49, 23);
            btnSquare.TabIndex = 9;
            btnSquare.Text = "x²";
            btnSquare.UseVisualStyleBackColor = false;
            btnSquare.Click += btnSquare_Click;
            // 
            // btnSquareRoot
            // 
            btnSquareRoot.BackColor = Color.LavenderBlush;
            btnSquareRoot.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnSquareRoot.Location = new Point(93, 147);
            btnSquareRoot.Name = "btnSquareRoot";
            btnSquareRoot.Size = new Size(49, 23);
            btnSquareRoot.TabIndex = 8;
            btnSquareRoot.Text = "√";
            btnSquareRoot.UseVisualStyleBackColor = false;
            btnSquareRoot.Click += btnSquareRoot_Click;
            // 
            // btnPercent
            // 
            btnPercent.BackColor = Color.LavenderBlush;
            btnPercent.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnPercent.Location = new Point(38, 147);
            btnPercent.Name = "btnPercent";
            btnPercent.Size = new Size(49, 23);
            btnPercent.TabIndex = 7;
            btnPercent.Text = "%";
            btnPercent.UseVisualStyleBackColor = false;
            btnPercent.Click += btnPercent_Click;
            // 
            // lblMemoria
            // 
            lblMemoria.AutoSize = true;
            lblMemoria.BackColor = Color.LavenderBlush;
            lblMemoria.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblMemoria.Location = new Point(269, 110);
            lblMemoria.Name = "lblMemoria";
            lblMemoria.Size = new Size(39, 15);
            lblMemoria.TabIndex = 6;
            lblMemoria.Text = "M = 0";
            // 
            // btnMR
            // 
            btnMR.BackColor = Color.LavenderBlush;
            btnMR.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnMR.Location = new Point(93, 106);
            btnMR.Name = "btnMR";
            btnMR.Size = new Size(49, 23);
            btnMR.TabIndex = 5;
            btnMR.Text = "MR";
            btnMR.UseVisualStyleBackColor = false;
            btnMR.Click += btnMR_Click;
            // 
            // btnMPlus
            // 
            btnMPlus.BackColor = Color.LavenderBlush;
            btnMPlus.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnMPlus.Location = new Point(148, 106);
            btnMPlus.Name = "btnMPlus";
            btnMPlus.Size = new Size(49, 23);
            btnMPlus.TabIndex = 4;
            btnMPlus.Text = "M+";
            btnMPlus.UseVisualStyleBackColor = false;
            btnMPlus.Click += btnMPlus_Click;
            // 
            // btnMMinus
            // 
            btnMMinus.BackColor = Color.LavenderBlush;
            btnMMinus.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnMMinus.Location = new Point(203, 106);
            btnMMinus.Name = "btnMMinus";
            btnMMinus.Size = new Size(49, 23);
            btnMMinus.TabIndex = 3;
            btnMMinus.Text = "M-";
            btnMMinus.UseVisualStyleBackColor = false;
            btnMMinus.Click += btnMMinus_Click;
            // 
            // btnMC
            // 
            btnMC.BackColor = Color.LavenderBlush;
            btnMC.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnMC.Location = new Point(38, 106);
            btnMC.Name = "btnMC";
            btnMC.Size = new Size(49, 23);
            btnMC.TabIndex = 2;
            btnMC.Text = "MC";
            btnMC.UseVisualStyleBackColor = false;
            btnMC.Click += btnMC_Click;
            // 
            // txtRezultati
            // 
            txtRezultati.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtRezultati.Location = new Point(25, 43);
            txtRezultati.Name = "txtRezultati";
            txtRezultati.ReadOnly = true;
            txtRezultati.Size = new Size(282, 39);
            txtRezultati.TabIndex = 1;
            txtRezultati.Text = "0";
            txtRezultati.TextAlign = HorizontalAlignment.Right;
            // 
            // lblShprehja
            // 
            lblShprehja.AutoSize = true;
            lblShprehja.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblShprehja.Location = new Point(38, 19);
            lblShprehja.Name = "lblShprehja";
            lblShprehja.Size = new Size(0, 21);
            lblShprehja.TabIndex = 0;
            // 
            // pnlHistoria
            // 
            pnlHistoria.Controls.Add(btnPastroHistorikun);
            pnlHistoria.Controls.Add(lstHistoria);
            pnlHistoria.Controls.Add(label1lblTitulliHistorikut);
            pnlHistoria.Location = new Point(384, 12);
            pnlHistoria.Name = "pnlHistoria";
            pnlHistoria.Size = new Size(237, 387);
            pnlHistoria.TabIndex = 0;
            // 
            // btnPastroHistorikun
            // 
            btnPastroHistorikun.BackColor = Color.LavenderBlush;
            btnPastroHistorikun.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPastroHistorikun.Location = new Point(59, 347);
            btnPastroHistorikun.Name = "btnPastroHistorikun";
            btnPastroHistorikun.Size = new Size(124, 25);
            btnPastroHistorikun.TabIndex = 2;
            btnPastroHistorikun.Text = "Pastro historikun";
            btnPastroHistorikun.UseVisualStyleBackColor = false;
            btnPastroHistorikun.Click += btnPastroHistorikun_Click;
            // 
            // lstHistoria
            // 
            lstHistoria.BackColor = Color.Ivory;
            lstHistoria.FormattingEnabled = true;
            lstHistoria.Location = new Point(17, 43);
            lstHistoria.Name = "lstHistoria";
            lstHistoria.Size = new Size(203, 289);
            lstHistoria.TabIndex = 1;
            lstHistoria.SelectedIndexChanged += lstHistoria_SelectedIndexChanged;
            // 
            // label1lblTitulliHistorikut
            // 
            label1lblTitulliHistorikut.AutoSize = true;
            label1lblTitulliHistorikut.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1lblTitulliHistorikut.Location = new Point(43, 16);
            label1lblTitulliHistorikut.Name = "label1lblTitulliHistorikut";
            label1lblTitulliHistorikut.Size = new Size(56, 15);
            label1lblTitulliHistorikut.TabIndex = 0;
            label1lblTitulliHistorikut.Text = "Historiku";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Lavender;
            ClientSize = new Size(633, 411);
            Controls.Add(pnlHistoria);
            Controls.Add(pnlKalkulator);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Makina_Llogaritese";
            KeyDown += Form1_Keydown;
            pnlKalkulator.ResumeLayout(false);
            pnlKalkulator.PerformLayout();
            pnlHistoria.ResumeLayout(false);
            pnlHistoria.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlKalkulator;
        private Panel pnlHistoria;
        private Label lblShprehja;
        private Button btnMR;
        private Button btnMPlus;
        private Button btnMMinus;
        private Button btnMC;
        private TextBox txtRezultati;
        private Button btnEquals;
        private Button btnDecimal;
        private Button btnSign;
        private Button btnDigit0;
        private Button btnDivide;
        private Button btnMultiply;
        private Button btnDigit3;
        private Button btnDigit2;
        private Button btnDigit1;
        private Button btnSubtract;
        private Button btnAdd;
        private Button btnDigit6;
        private Button btnDigit5;
        private Button btnDigit4;
        private Button btnClearEntry;
        private Button btnBackspace;
        private Button btnDigit9;
        private Button btnDigit8;
        private Button btnDigit7;
        private Button btnClear;
        private Button btnReciprocal;
        private Button btnSquare;
        private Button btnSquareRoot;
        private Button btnPercent;
        private Label lblMemoria;
        private Label label1lblTitulliHistorikut;
        private Button btnPastroHistorikun;
        private ListBox lstHistoria;
    }
}
