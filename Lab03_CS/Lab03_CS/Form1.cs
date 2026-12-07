using System;
using System.Drawing;
using System.Windows.Forms;

namespace Lab03_CS
{
    public partial class Form1 : Form
    {
        private readonly Random rng = new Random();
        public Form1()
        {
            InitializeComponent();

            KeyPreview = true;

            Load += Form1_Load;
            Resize += Form1_Resize;
            KeyDown += Form1_KeyDown;

            btnX.Click += btnX_Click;
            btnY.Click += btnY_Click;
            btnRastesisht.Click += btnRastesisht_Click;
            btnRivendos.Click += btnRivendos_Click;
        }
        private void Form1_Load(object? sender, EventArgs e)
        {
            VendosNeQender();
        }
        private void Leviz(int dx, int dy)
        {
            try
            {
                int xRi;
                int yRi;
                int xRiPasKufirit;
                int yRiPasKufirit;

                checked
                {
                    xRi = lblTopi.Left + dx;
                    yRi = lblTopi.Top + dy;

                    if (xRi < 0 || xRi + lblTopi.Width > ClientSize.Width)
                    {
                        dx = -dx;
                    }

                    if (yRi < 0 || yRi + lblTopi.Height > ClientSize.Height)
                    {
                        dy = -dy;
                    }

                    xRiPasKufirit = lblTopi.Left + dx;
                    yRiPasKufirit = lblTopi.Top + dy;
                }

                int xMaksimal = Math.Max(0, ClientSize.Width - lblTopi.Width);
                int yMaksimal = Math.Max(0, ClientSize.Height - lblTopi.Height);

                lblTopi.Left = Math.Max(0, Math.Min(xRiPasKufirit, xMaksimal));
                lblTopi.Top = Math.Max(0, Math.Min(yRiPasKufirit, yMaksimal));

                PerditesoStatusin();
            }
            catch (OverflowException ex)
            {
                MessageBox.Show(
                    "Ndodhi tejkalim gjatë llogaritjes së pozicionit: " + ex.Message,
                    "Gabim",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void PerditesoStatusin()
        {
            lblStatus.Text = $"X: {lblTopi.Left}, Y: {lblTopi.Top}";
        }

        private void VendosNeQender()
        {
            lblTopi.Left = Math.Max(0, (ClientSize.Width - lblTopi.Width) / 2);
            lblTopi.Top = Math.Max(0, (ClientSize.Height - lblTopi.Height) / 2);

            PerditesoStatusin();
        }

        private int MerrHapin()
        {
            return Decimal.ToInt32(nudHapi.Value);
        }

        private void btnX_Click(object? sender, EventArgs e)
        {
            Leviz(20, 0);
        }

        private void btnY_Click(object? sender, EventArgs e)
        {
            Leviz(0, 20);
        }

        private void btnRastesisht_Click(object? sender, EventArgs e)
        {
            switch (rng.Next(4))
            {
                case 0:
                    Leviz(20, 0);
                    break;

                case 1:
                    Leviz(-20, 0);
                    break;

                case 2:
                    Leviz(0, 20);
                    break;

                case 3:
                    Leviz(0, -20);
                    break;
            }

            lblTopi.BackColor = Color.FromArgb(
                rng.Next(256),
                rng.Next(256),
                rng.Next(256));
        }

        private void btnRivendos_Click(object? sender, EventArgs e)
        {
            lblTopi.BackColor = SystemColors.Control;
            VendosNeQender();
        }

        private void Form1_KeyDown(object? sender, KeyEventArgs e)
        {
            int hapi = MerrHapin();

            switch (e.KeyCode)
            {
                case Keys.Left:
                    Leviz(-hapi, 0);
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    break;

                case Keys.Right:
                    Leviz(hapi, 0);
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    break;

                case Keys.Up:
                    Leviz(0, -hapi);
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    break;

                case Keys.Down:
                    Leviz(0, hapi);
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    break;
            }
        }

        private void Form1_Resize(object? sender, EventArgs e)
        {
            if (lblTopi != null && lblStatus != null)
            {
                VendosNeQender();
            }
        }
    }
}