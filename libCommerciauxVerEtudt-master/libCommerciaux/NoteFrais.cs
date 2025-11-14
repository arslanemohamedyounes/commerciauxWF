using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace libCommerciaux
{
    public class NoteFrais
    {
        protected DateTime dateNoteFrais;
        protected Commercial leCommercial;
        protected double montantARembourser;
        
        protected bool estRembourse;
        protected int numero;

        public DateTime DateNoteFrais
        {
            get => dateNoteFrais;
            set => dateNoteFrais = value;
        }
        public Commercial LeCommercial
        {
            get => leCommercial;
            set => leCommercial = value;
        }
        
        public bool Rembourse
        {
            get => estRembourse;
            set => estRembourse = value;
        }
        public int Numero
        {
            get => numero;
            set => numero = value;
        }

        public double MontantARembourser
        {
            get => montantARembourser;
            set => montantARembourser = value;
        }
        public bool EstRembourse { get; set; }

        public NoteFrais(DateTime date, Commercial commercial)
        {
            this.dateNoteFrais = date;
            this.leCommercial = commercial;
            this.DateNoteFrais = date;
            this.LeCommercial = commercial;
            this.estRembourse = false;
            this.numero = 0;
            this.montantARembourser = 0.0;
        }

        public void MarquerCommeRembourse()
        {
            estRembourse = true;
            Rembourse = true;
            EstRembourse = true;
        }

        public void setMontantARembourser()
        {
            
            this.montantARembourser = this.calculMontantARembourser();
            
            this.MontantARembourser = this.montantARembourser;
        }
        virtual public double calculMontantARembourser() { return 0.0; }

        public override string ToString()
        {
            return $"Note de frais N°{Numero} - Date : {DateNoteFrais:dd/MM/yyyy HH:mm:ss} - Montant à rembourser: {(int)Math.Round(MontantARembourser)} euros - {(estRembourse ? "Remboursé" : "Non remboursé")}";
        }

        internal static void Add(NoteFrais nf)
        {
            throw new NotImplementedException();
        }

        public bool getEstRembourse()
        {
            return estRembourse;
        }
        
        public double getMontantARembourser() => MontantARembourser;
        public Commercial getLeCommercial() => LeCommercial;
        public void setRembourse() => this.estRembourse = true;
        public double setMontantARembourser(double montant)
        {
            this.montantARembourser = montant;
            this.MontantARembourser = montant;
            return montant;
        }

        public void RembourserUneNoteFrais()
        {
            
            this.setMontantARembourser();
            
            if (this.estRembourse) return;
            
            this.estRembourse = true;
            this.Rembourse = true;
            this.EstRembourse = true;

            try
            {
                this.leCommercial?.CumulNoteFraisRembourser();
            }
            catch
            {
                
            }
        }

    }
}
