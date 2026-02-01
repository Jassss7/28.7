using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibreriaHotel
{
    public class Cliente
    {
       
        public string CodiceFiscale { get; set; }
        public string Nome { get; set; }
        public string Cognome { get;  set; }
        public string Città { get; set; }
        public string Provincia { get; set; }
        public string NumeroT { get; set; }
        public string NumeroC {  get; set; }
        public string Email { get; set; }
        public override string ToString()
        {
            return $"{Nome}, {Cognome}";
        }
    }
}
