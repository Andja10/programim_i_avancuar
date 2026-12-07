namespace Lab03_CS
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
            lblTopi = new Label();
            btnX = new Button();
            btnY = new Button();
            btnRastesisht = new Button();
            btnRivendos = new Button();
            nudHapi = new NumericUpDown();
            lblStatus = new Label();
            ((System.ComponentModel.ISupportInitialize)nudHapi).BeginInit();
            SuspendLayout();
            // 
            // lblTopi
            // 
            lblTopi.AutoSize = true;
            lblTopi.Font = new Font("Lucida Bright", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTopi.Location = new Point(327, 134);
            lblTopi.Name = "lblTopi";
            lblTopi.Size = new Size(43, 22);
            lblTopi.TabIndex = 0;
            lblTopi.Text = "FTI";
            // 
            // btnX
            // 
            btnX.BackColor = Color.Wheat;
            btnX.Location = new Point(43, 36);
            btnX.Name = "btnX";
            btnX.Size = new Size(75, 23);
            btnX.TabIndex = 1;
            btnX.Text = "Leviz X";
            btnX.UseVisualStyleBackColor = false;
            // 
            // btnY
            // 
            btnY.BackColor = Color.Wheat;
            btnY.Location = new Point(43, 78);
            btnY.Name = "btnY";
            btnY.Size = new Size(75, 23);
            btnY.TabIndex = 2;
            btnY.Text = "Leviz Y";
            btnY.UseVisualStyleBackColor = false;
            // 
            // btnRastesisht
            // 
            btnRastesisht.BackColor = Color.Wheat;
            btnRastesisht.Location = new Point(43, 115);
            btnRastesisht.Name = "btnRastesisht";
            btnRastesisht.Size = new Size(96, 23);
            btnRastesisht.TabIndex = 3;
            btnRastesisht.Text = "Leviz rastesisht";
            btnRastesisht.UseVisualStyleBackColor = false;
            // 
            // btnRivendos
            // 
            btnRivendos.BackColor = Color.Wheat;
            btnRivendos.Location = new Point(43, 163);
            btnRivendos.Name = "btnRivendos";
            btnRivendos.Size = new Size(75, 23);
            btnRivendos.TabIndex = 4;
            btnRivendos.Text = "Rivendos";
            btnRivendos.UseVisualStyleBackColor = false;
            // 
            // nudHapi
            // 
            nudHapi.BackColor = Color.LightGoldenrodYellow;
            nudHapi.Location = new Point(43, 246);
            nudHapi.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            nudHapi.Name = "nudHapi";
            nudHapi.Size = new Size(120, 23);
            nudHapi.TabIndex = 5;
            nudHapi.Value = new decimal(new int[] { 20, 0, 0, 0 });
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(43, 290);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(51, 15);
            lblStatus.TabIndex = 6;
            lblStatus.Text = "X: 0, Y: 0";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SeaShell;
            ClientSize = new Size(534, 385);
            Controls.Add(lblStatus);
            Controls.Add(nudHapi);
            Controls.Add(btnRivendos);
            Controls.Add(btnRastesisht);
            Controls.Add(btnY);
            Controls.Add(btnX);
            Controls.Add(lblTopi);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)nudHapi).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTopi;
        private Button btnX;
        private Button btnY;
        private Button btnRastesisht;
        private Button btnRivendos;
        private NumericUpDown nudHapi;
        private Label lblStatus;
    }
}
