using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibreriaHotel
{
    public enum Tipologia
    {
        Singola,Doppia
    }
    public class Camera
    {
        public int Numero { get; set; }
        public string Descrizione { get; set; }
        public Tipologia Tipologia { get; set; }
        public override string ToString()
        {
            return $" Camera:{Numero} , {Descrizione} , {Tipologia}";
        }

    }
}
