namespace Darbelmarefa.Models
{
    public class Neighborhood
    {
        public int Id { get; set; }
        public string Name { get; set; } // مثل "الملز"
        public int CityId { get; set; }
        public City City { get; set; }
    }
}