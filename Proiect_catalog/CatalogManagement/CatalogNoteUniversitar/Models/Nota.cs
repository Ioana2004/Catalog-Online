using System; 
using Newtonsoft.Json; 

namespace CatalogNoteUniversitar.Models
{
    public class Nota
    {
        public Guid Id { get; set; }
        public Guid StudentId { get; set; }
        public Guid DisciplinaId { get; set; }
        public int ValoareNota { get; set; }
        public DateTime DataNotarii { get; set; }

        public Nota()
        {
            Id = Guid.NewGuid();
            DataNotarii = DateTime.Now; 
        }

        [JsonIgnore] 
        public Student Student { get; set; }
        [JsonIgnore]
        public Disciplina Disciplina { get; set; }
    }
}