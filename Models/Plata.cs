using System;

namespace Proiect_Udrea_Carina.Models
{
    public class Plata
    {
        public int Id { get; set; }
        public decimal Suma { get; set; }
        public DateTime DataPlatii { get; set; }

        
        public int ContractInchiereId { get; set; }
        public ContractInchiere Contract { get; set; }
    }
}
