using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text.Json;

namespace libCommerciaux
{
    public static class PersisteServiceCommercial
    {
        
        public static void sauve(ServiceCommercial sc, string path)
        {
            var field = typeof(ServiceCommercial).GetField("lesCommerciaux", BindingFlags.NonPublic | BindingFlags.Instance);
            var list = field?.GetValue(sc) as System.Collections.IEnumerable;
            var dtos = new List<CommercialDto>();

            if (list != null)
            {
                foreach (var c in list)
                {
                    var t = c.GetType();
                    var nom = t.GetMethod("getNom")?.Invoke(c, null) as string ?? string.Empty;
                    var prenom = t.GetMethod("getPrenom")?.Invoke(c, null) as string ?? string.Empty;
                    var puissance = (int)(t.GetMethod("getPuissanceVoiture")?.Invoke(c, null) ?? 0);
                    var categorie = (char)(t.GetMethod("getCategorie")?.Invoke(c, null) ?? '\0');

                    dtos.Add(new CommercialDto
                    {
                        Nom = nom,
                        Prenom = prenom,
                        PuissanceVoiture = puissance,
                        Categorie = categorie
                    });
                }
            }

            var options = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(dtos, options);
            File.WriteAllText(path, json);
        }

       
        public static ServiceCommercial charge(string path)
        {
            if (!File.Exists(path)) throw new FileNotFoundException(path);

            var json = File.ReadAllText(path);
            var dtos = JsonSerializer.Deserialize<List<CommercialDto>>(json);
            var sc = new ServiceCommercial();

            if (dtos != null)
            {
                var ctor = typeof(Commercial).GetConstructor(new[] { typeof(string), typeof(string), typeof(int), typeof(char) });
                foreach (var d in dtos)
                {
                    var commercial = (Commercial)ctor.Invoke(new object[] { d.Nom, d.Prenom, d.PuissanceVoiture, d.Categorie });
                    sc.ajouterCommercial(commercial);
                }
            }

            return sc;
        }

        private class CommercialDto
        {
            public string Nom { get; set; }
            public string Prenom { get; set; }
            public int PuissanceVoiture { get; set; }
            public char Categorie { get; set; }
        }
    }
}
