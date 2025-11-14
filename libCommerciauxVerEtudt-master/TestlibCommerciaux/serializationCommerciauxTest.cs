using libCommerciaux;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using System.Reflection;

namespace TestlibCommerciaux
{
    [TestClass]
    public class serializationCommerciauxTest
    {
        [TestMethod]
        public void SauveEtCharge_GardeLeNombreDeCommerciaux()
        {
            // Arranger
            var sc = new ServiceCommercial();
            sc.ajouterCommercial(new Commercial("Dupont", "Jean", 5, 'A'));
            sc.ajouterCommercial(new Commercial("Durand", "Alice", 7, 'B'));

            var path = "service_test.sr";
            if (File.Exists(path)) File.Delete(path);

            // Act
            PersisteServiceCommercial.sauve(sc, path);
            var sc1 = PersisteServiceCommercial.charge(path);

           
            var field = typeof(ServiceCommercial).GetField("lesCommerciaux", BindingFlags.NonPublic | BindingFlags.Instance);
            var list0 = field.GetValue(sc) as System.Collections.ICollection;
            var list1 = field.GetValue(sc1) as System.Collections.ICollection;

            // Assert
            Assert.IsNotNull(list0);
            Assert.IsNotNull(list1);
            Assert.AreEqual(list0.Count, list1.Count, "Le nombre de commerciaux après désérialisation doit être identique.");

            
            if (File.Exists(path)) File.Delete(path);
        }
    }
}