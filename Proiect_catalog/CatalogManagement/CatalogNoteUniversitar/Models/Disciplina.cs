using System; 

namespace CatalogNoteUniversitar.Models
{
    public class Disciplina
    {
        public Guid Id { get; set; }
        public string Nume { get; set; }
        public string Acronim { get; set; }
        public string TipEvaluare { get; set; } 

        public Disciplina()
        {
            Id = Guid.NewGuid(); 
        }
    }
}