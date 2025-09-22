namespace Darbelmarefa.Models
{
    public class Subject
    {
        public int Id { get; set; }
        public string Name { get; set; } // مثل "رياضيات"
        public int StageId { get; set; }
        public Stage Stage { get; set; }
    }
}