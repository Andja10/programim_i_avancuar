using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab04_Makina_Llogaritese
{
    public class Llogaritesi
    {
        public decimal Shto(decimal a, decimal b)
        {
            return a + b;
        }
        public decimal Zbrit(decimal a, decimal b)
        {
            return a - b;
        }
        public decimal Shumezo(decimal a, decimal b)
        {
            return a * b;
        }
        public decimal Pjesto(decimal a, decimal b)
        {
            if (b == 0m)
            {
                throw new DivideByZeroException("Nuk pjestohet me 0");
            }
            return a / b;
        }
        public decimal Katrori(decimal a)
        {
            return a*a;
        }
        public decimal Rrenja(decimal a)
        {
            if(a < 0m)
            {
                throw new ArgumentOutOfRangeException(nameof(a),"Rrenja e nje numri negativ nuk lejohet.");
            }
            return (decimal)Math.Sqrt((double)a);
        }
        public decimal Inversi(decimal a)
        {
            if(a == 0m)
            {
                throw new DivideByZeroException("Nuk mund te llogaritet /0.");
            }
            return 1m / a;
        }
        public decimal Perqindje(decimal baza, decimal perqindja)
        {
            return baza * perqindja/100m;
        }

    }
}
