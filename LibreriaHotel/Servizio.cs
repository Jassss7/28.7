using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibreriaHotel
{
   public class Servizio
    {
        public DateTime Data {  get; set; }
        public int Quantita {  get; set; }
        public float Prezzo {  get; set; }
        public string Descrizione { get; set; }
        public float GetPrezzo()
        {
            return Prezzo * (float)Quantita;
        }
        public override string ToString()
        {
            return $" Servizio : {Descrizione}, {Quantita} , {Data} , Prezzo:{Prezzo}";
        }
    }
}
