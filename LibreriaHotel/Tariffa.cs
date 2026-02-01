using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibreriaHotel
{
    public enum Trattamento { Pensionato , MezzoPensionato, PernottamentoConColazione }
   public class Tariffa
    {
        public Tipologia TipologiaCamera {  get; set; }
        public Trattamento Trattamento { get; set; }
        public DateTime DataInizio { get; set; }
        public DateTime DataFine { get; set; }
        public float GetTariffa()
        {
            float tariffa = 0;
            int Ngiorni = (DataFine - DataInizio).Days;


            if (Trattamento == Trattamento.Pensionato)
            {
                tariffa += 60;


            }
            else if (Trattamento == Trattamento.MezzoPensionato)
            {
                tariffa += 30;
            }
            else if (Trattamento == Trattamento.PernottamentoConColazione)
            {
                tariffa += 15;
            }
            if (TipologiaCamera == Tipologia.Singola)
            {
                tariffa += 100;
                return tariffa * Ngiorni;
            }
            tariffa += 200;
            return tariffa * Ngiorni;
  
        }
        
    }
}
