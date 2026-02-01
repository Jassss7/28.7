using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using LibreriaHotel;

namespace TestHotel
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void TestGetTariffa()
        {
            Tariffa t = new Tariffa
            {
                TipologiaCamera = Tipologia.Singola,
                Trattamento = Trattamento.Pensionato,
                DataInizio = new DateTime(2026, 2, 10),
                DataFine = new DateTime(2026, 2, 15)
            };

            float Risultato = (100 + 60) * 5;
            Assert.AreEqual(Risultato, t.GetTariffa());
        }

        [TestMethod]
        public void TestServizioPrezzo()
        {
            Servizio s = new Servizio { Prezzo = 10, Quantita = 3 };
            float Risultato = 30;
            Assert.AreEqual(Risultato, s.GetPrezzo());
        }

        [TestMethod]
        public void TestPrezzoFinalePrenotazione()
        {
            Cliente c = new Cliente { Nome = "boh", Cognome = "hodettoboh" };
            Camera cam = new Camera { Numero = 1, Tipologia = Tipologia.Singola };
            Tariffa t = new Tariffa
            {
                TipologiaCamera = Tipologia.Singola,
                Trattamento = Trattamento.MezzoPensionato,
                DataInizio = new DateTime(2026, 2, 1),
                DataFine = new DateTime(2026, 2, 3)
            };

            Prenotazione p = new Prenotazione
            {
                Cliente = c,
                Camera = cam,
                Tariffa = t,
                Caparra = 20
            };
            p.Servizio.Add(new Servizio { Prezzo = 15, Quantita = 2 });

            float Risultato = t.GetTariffa() + 30 - 20;
            Assert.AreEqual(Risultato, p.GetPrezzoFinale());
        }
    }
}
