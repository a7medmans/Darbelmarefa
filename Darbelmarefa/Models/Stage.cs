namespace Darbelmarefa.Models
{
    public class Stage
    {
        public int Id { get; set; }
        public string Name { get; set; } // مثل "ابتدائي"
        public List<Subject> SubSpecialties { get; set; }
    }
}