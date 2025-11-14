using System;
using System.Globalization;

namespace libCommerciaux
{
    public class RepasMidi : NoteFrais
    {
        private double montantFacture;

        public RepasMidi(DateTime date, Commercial leCommercial, double montantFacture)
            : base(date, leCommercial)
        {
            this.montantFacture = montantFacture;
            this.Numero = 1;
            this.setMontantARembourser();
        }

        public override double calculMontantARembourser()
        {
            
            return Math.Floor(montantFacture);
        }

        public override string ToString()
        {
            string facture = montantFacture.ToString("0.#", CultureInfo.CurrentCulture);
            string etat = (estRembourse ? "Remboursé" : "Non remboursé");
            return $"Repas - Numéro : {Numero} - Date : {DateNoteFrais:dd/MM/yyyy HH:mm:ss} - Montant à rembourser: {(int)Math.Floor(this.MontantARembourser)} euros - {etat} - payé : {facture} €";
        }
    }
}

