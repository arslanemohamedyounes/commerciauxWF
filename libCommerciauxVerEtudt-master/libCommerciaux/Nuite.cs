using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;

namespace libCommerciaux
{
    public class Nuite : NoteFrais
    {
        private double montantFacture;
        private char region;

        public Nuite(DateTime date, Commercial leCommercial, double montantFacture, char region)
            : base(date, leCommercial)
        {
            this.montantFacture = montantFacture;
            this.region = region;
            this.Numero = 1;
            this.setMontantARembourser(); 
        }
        public override double calculMontantARembourser()
        {
            
            if (region == 'A') return 65.0;
            
            return Math.Round(montantFacture * 0.65, 2);
        }

        public override string ToString()
        {
           
            string montantRemb = ((int)Math.Round(this.MontantARembourser)).ToString(CultureInfo.CurrentCulture);
            string facture = this.montantFacture.ToString("0.#", CultureInfo.CurrentCulture);
            string etat = (estRembourse ? "Remboursé" : "Non remboursé");
            return $"Nuité - Numéro : {Numero} - Date : {DateNoteFrais:dd/MM/yyyy HH:mm:ss} - Montant à rembourser: {montantRemb} euros - {etat} - payé : {facture} € - {region} -";
        }

        

        
        
    }
}