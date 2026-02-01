using System;
using System.Collections.Generic;
using LibreriaHotel;
Hotel hotel = new Hotel();

Cliente c1 = new Cliente { Nome = "Mario", Cognome = "Rossi" };
Cliente c2 = new Cliente { Nome = "Rospo", Cognome = "Losai" };
hotel.Clienti.Add(c1);
hotel.Clienti.Add(c2);

Camera cam1 = new Camera { Numero = 101, Tipologia = Tipologia.Singola, Descrizione = "NoAura" };
Camera cam2 = new Camera { Numero = 102, Tipologia = Tipologia.Doppia, Descrizione = "Aura" };
hotel.Camere.Add(cam1);
hotel.Camere.Add(cam2);

Prenotazione p1 = new Prenotazione
{
    Cliente = c1,
    Camera = cam1,
    Tariffa = new Tariffa { TipologiaCamera = cam1.Tipologia, Trattamento = Trattamento.MezzoPensionato, DataInizio = new DateTime(2026, 2, 10), DataFine = new DateTime(2026, 2, 15) },
    Caparra = 50,
    Inizio = new DateTime(2026, 2, 10),
    Fine = new DateTime(2026, 2, 15),
    Anno = 2026,
    Data = DateTime.Now
};
p1.Servizio.Add(new Servizio { Descrizione = "Spa", Quantita = 2, Prezzo = 20, Data = DateTime.Now });

Prenotazione p2 = new Prenotazione
{
    Cliente = c2,
    Camera = cam2,
    Tariffa = new Tariffa { TipologiaCamera = cam2.Tipologia, Trattamento = Trattamento.PernottamentoConColazione, DataInizio = new DateTime(2026, 3, 5), DataFine = new DateTime(2026, 3, 8) },
    Caparra = 30,
    Inizio = new DateTime(2026, 3, 5),
    Fine = new DateTime(2026, 3, 8),
    Anno = 2026,
    Data = DateTime.Now
};

hotel.Prenotazioni.Add(p1);
hotel.Prenotazioni.Add(p2);

foreach (var p in hotel.Prenotazioni)
{
    if (p.Camera.Numero == 101 && p.Anno == 2026) { Console.WriteLine(p); }
}

foreach (var p in hotel.Prenotazioni)
{
    if (p.Cliente.Cognome == "Losai") { Console.WriteLine(p); }
}

foreach (var p in hotel.Prenotazioni)
{
    if (p.Data.Date == DateTime.Now.Date) { Console.WriteLine(p); }
}

foreach (var p in hotel.Prenotazioni)
{
    Console.WriteLine(p);
}
      

