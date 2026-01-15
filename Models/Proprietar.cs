using System.Collections.Generic;

namespace Proiect_Udrea_Carina.Models
{
    public class Proprietar
    {
        public int Id { get; set; }
        public string Nume { get; set; }
        public string Telefon { get; set; }

        public List<Proprietate> Proprietati { get; set; }
    }
}
