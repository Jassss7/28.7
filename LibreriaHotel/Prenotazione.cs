namespace LibreriaHotel
{
     
    public class Prenotazione
    {
        public Camera Camera {  get; set; }
        public Cliente Cliente { get; set; }
        public DateTime Data {  get; set; }
        public float Caparra { get; set; } 
       public Tariffa Tariffa {  get; set ; }
        public int Anno { get; set; }
        public DateTime Inizio {  get; set; }
        public DateTime Fine { get; set; }
        public List<Servizio> Servizio { get; set; } = new List<Servizio>();
        public float GetPrezzoFinale()
        {
            float totale = 0;
            foreach(var servizio in Servizio)
            {
                totale += servizio.GetPrezzo();
            }
            return totale + Tariffa.GetTariffa() - Caparra;
        }
        public override string ToString()
        {
            return $"{Cliente} , {Camera} , {Data} , {Caparra} , PrezzoFinale:{GetPrezzoFinale()}, Dal :{Inizio} ,al: {Fine}";
        }
    }

}
