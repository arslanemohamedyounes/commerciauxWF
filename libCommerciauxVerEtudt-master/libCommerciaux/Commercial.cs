using System;
using System.Collections.Generic;

namespace libCommerciaux
{
    public class Commercial
    {
        private string nom;
        private string prenom;
        private int puissanceVoiture;
        private char categorie;
        private List<object> mesNotes;

        public Commercial(string nom, string prenom, int puissanceVoiture, char categorie)
        {
            this.nom = nom;
            this.prenom = prenom;
            this.puissanceVoiture = puissanceVoiture;
            this.categorie = categorie;
            this.mesNotes = new List<object>();
        }

        public string getNom() => nom;
        public string getPrenom() => prenom;
        public int getPuissanceVoiture() => puissanceVoiture;
        public char getCategorie() => categorie;
        public IEnumerable<object> getMesNoteFrais() => mesNotes;

        public void ajouterNote(DateTime date, int nbKm)
        {
            var note = new FraisTransport(date, this, nbKm);
            mesNotes.Add(note);
        }

        public void ajouterNote(DateTime date, double montantFacture)
        {
            var note = new RepasMidi(date, this, montantFacture);
            mesNotes.Add(note);
        }

        public void ajouterNote(DateTime date, double montantFacture, char region)
        {
            var note = new Nuite(date, this, montantFacture, region);
            mesNotes.Add(note);
        }

        public override string ToString()
        {
            return $"Nom : {nom} Prénom : {prenom} Puissance voiture : {puissanceVoiture} Categorie : {categorie}";
        }

        public void CumulNoteFraisRembourser() 
        {
            double total = 0.0;
            foreach (var note in mesNotes)
            {
                if (note is NoteFrais nf && !nf.Rembourse)
                {
                    total += nf.MontantARembourser;
                }
            }
            Console.WriteLine($"Total des notes de frais à rembourser : {total}");
        }
    }
}
