using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace libCommerciaux
{
    public class FraisTransport : NoteFrais
    {
        private int nbKm;

        public int NbKm => nbKm;

        public DateTime Date => DateNoteFrais;

        public FraisTransport(DateTime date, Commercial leCommercial, int nbKm)
            : base(date, leCommercial)
        {
            this.nbKm = nbKm;
            this.setMontantARembourser(); 
        }

        public override double calculMontantARembourser()
        {
            
            return nbKm * 0.5;
        }
    }
}
