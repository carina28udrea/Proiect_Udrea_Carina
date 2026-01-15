using Proiect_Udrea_Carina.Models;
using System.Collections.Generic; 
namespace Proiect_Udrea_Carina  
{
    public class Proprietate
    {
        public int Id { get; set; }
        public string Adresa { get; set; }
        public decimal Pret { get; set; }
        public int Camere { get; set; }

        public int ProprietarId { get; set; }
        public Proprietar Proprietar { get; set; }

        public List<ContractInchiere> Contracte { get; set; }
    }
}
