using System;

namespace Darbelmarefa.Models
{
    public class Request
    {
        public int Id { get; set; }
        public string PhoneNumber { get; set; }
        public int CityId { get; set; }
        public int NeighborhoodId { get; set; }
        public string Subject { get; set; }
        public string Stage { get; set; }
        public string GenderPreference { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public string Status { get; set; } = "Pending";  // Pending, Contacted, Completed
        public string CityName { get; internal set; }
        public string NeighborhoodName { get; internal set; }
    }
}