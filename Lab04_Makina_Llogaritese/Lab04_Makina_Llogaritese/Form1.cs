using System;
using System.Windows.Forms;
using System.Globalization;
using System.Collections.Generic;

namespace Lab04_Makina_Llogaritese
{
    public partial class Form1 : Form
    {
        private readonly Llogaritesi llogaritesi = new Llogaritesi();
        private readonly List<Historia> historia = new List<Historia>();

        private decimal memoria = 0m;
        private decimal vleraPare;
        private string operatori = "";
        private bool nisNUmerTeRi = true;
        public Form1()
        {
            InitializeComponent();
            KeyPreview = true;
        }

        private void btnDigit0_Click(object sender, EventArgs e)
        {
            if (sender is not Button butoni)
                return;
            string shifra = butoni.Tag?.ToString() ?? "";
            if (shifra == "")
                return;
            Futshifren(shifra);
        }
        private void Futshifren(string shifra)
        {
            if (nisNUmerTeRi)
            {
                txtRezultati.Text = shifra;
                nisNUmerTeRi = false;
            }
            else if (txtRezultati.Text == "0")
            {
                txtRezultati.Text = shifra;
            }
            else
            {
                txtRezultati.Text += shifra;
            }
        }

        private void btnDecimal_Click(object sender, EventArgs e)
        {
            string ndarasi = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;
            if (nisNUmerTeRi)
            {
                txtRezultati.Text = "0" + ndarasi;
                nisNUmerTeRi = false;
            }
            else if (!txtRezultati.Text.Contains(ndarasi))
            {
                txtRezultati.Text += ndarasi;
            }
        }
        private decimal LexoNumrin()
        {
            bool eshteNumer = decimal.TryParse(txtRezultati.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal vlera);
            if (!eshteNumer)

                throw new FormatException("Numri ne ekran nuk eshte i vlefshem.");
            return vlera;
        }
        private void ZgjidhOperatorin(string simboli)
        {
            try
            {
                decimal numriAktual = LexoNumrin();
                if (operatori != "" && !nisNUmerTeRi)
                {
                    numriAktual = KryejVeprimin(vleraPare, numriAktual);
                    txtRezultati.Text = numriAktual.ToString(CultureInfo.CurrentCulture);
                }
                vleraPare = numriAktual;
                operatori = simboli;
                nisNUmerTeRi = true;

                lblShprehja.Text = vleraPare.ToString(CultureInfo.CurrentCulture) + " " + operatori;

            }
            catch (DivideByZeroException gabim)
            {
                ShfaqGabimin(gabim.Message);
            }
            catch (OverflowException)
            {
                ShfaqGabimin("Vlera eshte teper e madhe");
            }
            catch (FormatException gabim)
            {
                ShfaqGabimin(gabim.Message);
            }
        }
        private decimal KryejVeprimin(decimal a, decimal b)
        {
            switch (operatori)
            {
                case "+":
                    return llogaritesi.Shto(a, b);
                case "-":
                    return llogaritesi.Zbrit(a, b);
                case "*":
                    return llogaritesi.Shumezo(a, b);
                case "/":
                    return llogaritesi.Pjesto(a, b);
                default:
                    return b;
            }
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            ZgjidhOperatorin("+");
        }

        private void btnSubtract_Click(object sender, EventArgs e)
        {
            ZgjidhOperatorin("-");
        }

        private void btnMultiply_Click(object sender, EventArgs e)
        {
            ZgjidhOperatorin("*");
        }

        private void btnDivide_Click(object sender, EventArgs e)
        {
            ZgjidhOperatorin("/");
        }

        private void btnEquals_Click(object sender, EventArgs e)
        {
            if (operatori == "")
                return;
            try
            {
                decimal vleraDyte = LexoNumrin();
                decimal rezultati = KryejVeprimin(vleraPare, vleraDyte);

                string shprehja = vleraPare.ToString(CultureInfo.CurrentCulture) + " " + operatori + " " + vleraDyte.ToString(CultureInfo.CurrentCulture) + " =";
                lblShprehja.Text = shprehja;
                txtRezultati.Text = rezultati.ToString(CultureInfo.CurrentCulture);
                ShtoNeHistorik(shprehja, rezultati);
                operatori = "";
                nisNUmerTeRi = true;
            }
            catch (DivideByZeroException gabim)
            {
                ShfaqGabimin(gabim.Message);
            }
            catch (OverflowException)
            {
                ShfaqGabimin("Vlera eshte teper e madhe");
            }
            catch (FormatException gabim)
            {
                ShfaqGabimin(gabim.Message);
            }
        }
        private void ShfaqGabimin(string mesazhi)
        {
            MessageBox.Show(mesazhi, "Gabim", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtRezultati.Text = "0";
            lblShprehja.Text = "";
            operatori = "";
            nisNUmerTeRi = true;

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtRezultati.Text = "0";
            lblShprehja.Text = "";
            vleraPare = 0m;
            operatori = "";
            nisNUmerTeRi = true;
        }

        private void btnClearEntry_Click(object sender, EventArgs e)
        {
            txtRezultati.Text = "0";
            nisNUmerTeRi = true;
        }

        private void btnBackspace_Click(object sender, EventArgs e)
        {
            string tekst = txtRezultati.Text;
            if (string.IsNullOrEmpty(tekst) || tekst == "0" || tekst == "Gabim")
            {
                txtRezultati.Text = "0";
                nisNUmerTeRi = true;
                return;
            }
            if (tekst.Length <= 1 || (tekst.Length == 2 && tekst.StartsWith("-")))
            {
                txtRezultati.Text = "0";
            }
            else
            {
                txtRezultati.Text = tekst.Substring(0, tekst.Length - 1);
            }
            nisNUmerTeRi = false;
        }
        private void VeprimUnar(string emri, Func<decimal, decimal> veprimi)
        {
            try
            {
                decimal aktual = LexoNumrin();
                decimal rezultati = veprimi(aktual);
                txtRezultati.Text = rezultati.ToString(CultureInfo.CurrentCulture);
                string shprehja = emri + "(" + aktual.ToString(CultureInfo.CurrentCulture) + ") =";
                lblShprehja.Text = shprehja;
                ShtoNeHistorik(shprehja, rezultati);
                nisNUmerTeRi = operatori == "";
            }
            catch (DivideByZeroException gabim)
            {
                ShfaqGabimin(gabim.Message);
            }
            catch (ArgumentOutOfRangeException gabim)
            {
                ShfaqGabimin(gabim.Message);
            }
            catch (OverflowException)
            {
                ShfaqGabimin("Vlera eshte teper e madhe");
            }
            catch (FormatException gabim)
            {
                ShfaqGabimin(gabim.Message);
            }
        }
        private void pnlKalkulator_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnSign_Click(object sender, EventArgs e)
        {
            try
            {
                decimal aktual = LexoNumrin();
                txtRezultati.Text = (-aktual).ToString(CultureInfo.CurrentCulture);
            }
            catch (ArgumentOutOfRangeException gabim)
            {
                ShfaqGabimin(gabim.Message);
            }
            catch (OverflowException)
            {
                ShfaqGabimin("Vlera eshte e madhe");
            }
        }

        private void btnPercent_Click(object sender, EventArgs e)
        {
            try
            {
                decimal aktual = LexoNumrin();
                decimal rezultati;

                if (operatori == "+" || operatori == "-")
                {
                    rezultati = llogaritesi.Perqindje(vleraPare,aktual);
                        
                }
                else if (operatori == "*" || operatori == "x" || operatori == "/" || operatori == "÷")
                {
                    rezultati = llogaritesi.Perqindje(1m, aktual);
                }
                else
                {
                    rezultati = llogaritesi.Perqindje(1m, aktual);
                }

                    txtRezultati.Text = rezultati.ToString(CultureInfo.CurrentCulture);
                    nisNUmerTeRi = false;
                 }
            catch (OverflowException)
            {
                ShfaqGabimin("Vlera eshte e madhe");
            }
            catch (FormatException gabim)
            {
                ShfaqGabimin(gabim.Message);
            }

        }
        private void ShtoNeHistorik(string shprehja, decimal rezultati)
        {
            Historia rreshti = new Historia(shprehja, rezultati);
            historia.Insert(0, rreshti);
            string tekst = shprehja + " " + rezultati.ToString(CultureInfo.CurrentCulture);
            lstHistoria.Items.Insert(0, tekst);
        }


        private void lstHistoria_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = lstHistoria.SelectedIndex;
            if (index < 0 || index >= historia.Count)
                return;
            Historia rreshti = historia[index];

            txtRezultati.Text = rreshti.Rezultati.ToString(CultureInfo.CurrentCulture);
            lblShprehja.Text = rreshti.Shprehja;
            operatori = "";
            nisNUmerTeRi = true;


        }

        private void btnSquare_Click(object sender, EventArgs e)
        {
            VeprimUnar("x²", llogaritesi.Katrori);
        }

        private void btnSquareRoot_Click(object sender, EventArgs e)
        {
            VeprimUnar("√", llogaritesi.Rrenja);
        }

        private void btnReciprocal_Click(object sender, EventArgs e)
        {
            VeprimUnar("1/x", llogaritesi.Inversi);
        }

        private void btnMC_Click(object sender, EventArgs e)
        {
            memoria = 0m;
            lblMemoria.Text = "M=0";
        }

        private void btnMR_Click(object sender, EventArgs e)
        {
            txtRezultati.Text = memoria.ToString(CultureInfo.CurrentCulture);
            nisNUmerTeRi = true;
        }

        private void btnMPlus_Click(object sender, EventArgs e)
        {
            try
            {
                memoria = checked(memoria + LexoNumrin());
                lblMemoria.Text = "M= " + memoria.ToString(CultureInfo.CurrentCulture);
            }
            catch (OverflowException)
            {
                ShfaqGabimin("Vlera eshte e madhe");

            }
            catch (FormatException gabim)
            {
                ShfaqGabimin(gabim.Message);
            }
        }

        private void btnMMinus_Click(object sender, EventArgs e)
        {
            try
            {
                memoria = checked(memoria - LexoNumrin());
                lblMemoria.Text = "M= " + memoria.ToString(CultureInfo.CurrentCulture);
            }
            catch (OverflowException)
            {
                ShfaqGabimin("Vlera eshte e madhe");

            }
            catch (FormatException gabim)
            {
                ShfaqGabimin(gabim.Message);
            }
        }
        private void Form1_Keydown(object sender, KeyEventArgs e)
        {
            //Numri shumezohet edhe me shift+8
            if (e.KeyCode == Keys.Multiply || (e.KeyCode == Keys.D8 && e.Shift))
            {
                ZgjidhOperatorin("*");
                e.Handled = true;
                e.SuppressKeyPress = true;
                return;
            }
            //Shifrat ne rreshtin e siperm te tastieres
            if ((int)e.KeyCode >= (int)Keys.D0 && (int)e.KeyCode <= (int)Keys.D9 && !e.Shift)
            {
                string shifra = ((int)e.KeyCode - (int)Keys.D0).ToString();
                Futshifren(shifra);
                e.Handled = true;
                return;
            }
            //Shifrat ne tastieren numerike
            if ((int)e.KeyCode >= (int)Keys.NumPad0 && (int)e.KeyCode <= (int)Keys.NumPad9)
            {
                string shifra = ((int)e.KeyCode - (int)Keys.NumPad0).ToString();
                Futshifren(shifra);
                e.Handled = true;
                return;
            }
            switch (e.KeyCode)
            {
                case Keys.Add:
                case Keys.Oemplus:
                    ZgjidhOperatorin("+");
                    break;
                case Keys.Subtract:
                case Keys.OemMinus:
                    ZgjidhOperatorin("-");
                    break;
                case Keys.Divide:
                case Keys.OemQuestion:
                    ZgjidhOperatorin("/");
                    break;
                case Keys.Enter:
                    btnEquals_Click(sender, e);
                    break;
                case Keys.Back:
                    btnBackspace_Click(sender, e);
                    break;
                case Keys.Escape:
                    btnClear_Click(sender, e);
                    break;
                case Keys.Decimal:
                case Keys.Oemcomma:
                case Keys.OemPeriod:
                    btnDecimal_Click(sender, e);
                    break;
                default:
                    return;
            }
            e.Handled = true;
            e.SuppressKeyPress = true;
        }

        private void btnPastroHistorikun_Click(object sender, EventArgs e)
        {
            historia.Clear();
            lstHistoria.Items.Clear();
        }
    }
}
