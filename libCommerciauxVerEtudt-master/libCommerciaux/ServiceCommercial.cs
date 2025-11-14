using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace libCommerciaux
{
    public class ServiceCommercial
    {
        private List<Commercial> lesCommerciaux = new List<Commercial>();

        public void ajouterCommercial(Commercial commercial)
        {
            lesCommerciaux.Add(commercial);
        }

        public int nbFraisNonRembourses()
        {
            int count = 0;
            foreach (var commercial in lesCommerciaux)
            {
                count += commercial.getMesNoteFrais()
                    .Cast<dynamic>()
                    .Count(f => !f.getEstRembourse());
            }
            return count;
        }

        
    } 
}
