using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab04_Makina_Llogaritese
{
    public class Historia
    {
        public string Shprehja { get; set; }
        public decimal Rezultati { get; set; }
        public Historia(string shprehja, decimal rezultati)
        {
            Shprehja = shprehja;
            Rezultati = rezultati;
        }
        public override string ToString()
        {
                return Shprehja + " " + Rezultati.ToString(System.Globalization.CultureInfo.CurrentCulture);
        }
    }
}
