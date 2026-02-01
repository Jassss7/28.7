using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibreriaHotel
{
    public class Hotel
    {
        public List<Prenotazione> Prenotazioni { get; set; } = new List<Prenotazione>();
        public List<Camera> Camere { get; set; } = new List<Camera>();
        public List<Cliente> Clienti {  get; set; } = new List<Cliente>();
    }
}
