//using System;
//using System.Collections.Generic;
//using Darbelmarefa.Models;

//namespace Darbelmarefa.ViewModels
//{
//    public class RequestViewModel
//    {
//        public IEnumerable<Stage> Stages { get; set; }
//        public int? CityId { get; set; } // موجود مسبقًا
//        public int? NeighborhoodId { get; set; } // موجود مسبقًا
//        public string CityName { get; set; } // إضافة
//        public DateTime? CreatedDate { get; set; } // إضافة
//        public string GenderPreference { get; set; } // إضافة
//        public int? Id { get; set; } // إضافة
//        public string NeighborhoodName { get; set; } // إضافة
//        public string PhoneNumber { get; set; } // إضافة
//        public string Stage { get; set; } // إضافة
//        public string Status { get; set; } // إضافة
//        public string Subject { get; set; } // إضافة
//    }
//}

using System;
using System.Collections.Generic;
using Darbelmarefa.Models;

namespace Darbelmarefa.ViewModels
{
    public class RequestViewModel
    {
        // Add these properties to match usage in AdminController
        public int Id { get; set; }
        public string PhoneNumber { get; set; }
        public string CityName { get; set; }
        public string NeighborhoodName { get; set; }
        public string Subject { get; set; }
        public string Stage { get; set; }
        public string GenderPreference { get; set; }
        public DateTime CreatedDate { get; set; }
        public string Status { get; set; }

        // Existing property
        public IEnumerable<Stage> Stages { get; set; }
        public IEnumerable<City> Cities { get; set; }
        public IEnumerable<Neighborhood> Neighborhoods { get; set; }

        public int? SelectedStageId { get; set; }
        public int? CityId { get; set; }
        public int? NeighborhoodId { get; set; }
        public string SelectedSubject { get; set; }
        public string SelectedStage { get; set; }
    }
}
