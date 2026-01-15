using System.Collections.Generic;

namespace Proiect_Udrea_Carina.Models
{
    public class Chirias
    {
        public int Id { get; set; }
        public string Nume { get; set; }
        public string Email { get; set; }

        
        public List<ContractInchiere> Contracte { get; set; }
    }
}
