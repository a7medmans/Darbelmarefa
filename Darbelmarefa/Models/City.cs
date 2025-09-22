namespace Darbelmarefa.Models
{
    public class City
    {
        public int Id { get; set; }
        public string Name { get; set; } // مثل "الرياض"
        public List<Neighborhood> Neighborhoods { get; set; }
    }
}