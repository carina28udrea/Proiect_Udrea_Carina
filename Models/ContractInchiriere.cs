using System;

namespace Proiect_Udrea_Carina.Models
{
    public class ContractInchiere
    {
        public int Id { get; set; }
        public DateTime DataStart { get; set; }
        public DateTime DataFinal { get; set; }

      
        public int ProprietateId { get; set; }
        public Proprietate Proprietate { get; set; }

       
        public int ChiriasId { get; set; }
        public Chirias Chirias { get; set; }
    }
}
