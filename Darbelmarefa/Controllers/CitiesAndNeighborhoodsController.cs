using Microsoft.AspNetCore.Mvc;
using Darbelmarefa.Repositories;
using Darbelmarefa.Models;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;

namespace Darbelmarefa.Controllers
{
    [Route("Admin/CitiesAndNeighborhoods")]
    public class CitiesAndNeighborhoodsController : Controller
    {
        private readonly ICityRepository _cityRepository;
        private readonly INeighborhoodRepository _neighborhoodRepository;

        public CitiesAndNeighborhoodsController(ICityRepository cityRepository, INeighborhoodRepository neighborhoodRepository)
        {
            _cityRepository = cityRepository;
            _neighborhoodRepository = neighborhoodRepository;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string searchTerm = "")
        {
            var allCities = await _cityRepository.GetAllAsync();
            var allNeighborhoods = await _neighborhoodRepository.GetAllAsync();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                // تصفية الأحياء بناءً على اسم الحي
                var matchedNeighborhoods = allNeighborhoods.Where(n => n.Name.Contains(searchTerm)).ToList();
                if (matchedNeighborhoods.Any())
                {
                    // الحصول على المدن المرتبطة بالأحياء المطابقة
                    var cityIdsFromNeighborhoods = matchedNeighborhoods.Select(n => n.CityId).Distinct().ToList();
                    allCities = allCities.Where(c => cityIdsFromNeighborhoods.Contains(c.Id)).ToList();
                    allNeighborhoods = matchedNeighborhoods; // عرض الأحياء المطابقة فقط
                }
                else
                {
                    // إذا لم يكن هناك أحياء مطابقة، تصفية المدن فقط
                    allCities = allCities.Where(c => c.Name.Contains(searchTerm)).ToList();
                    allNeighborhoods = allNeighborhoods.Where(n => allCities.Select(c => c.Id).Contains(n.CityId)).ToList();
                }
            }

            // سجل تصحيح
            if (allCities == null || !allCities.Any())
            {
                System.Diagnostics.Debug.WriteLine("No cities found in allCities.");
            }
            if (allNeighborhoods == null || !allNeighborhoods.Any())
            {
                System.Diagnostics.Debug.WriteLine("No neighborhoods found in allNeighborhoods.");
            }

            ViewBag.Cities = allCities;
            ViewBag.Neighborhoods = allNeighborhoods;
            return View();
        }

        [HttpPost("AddCity")]
        public async Task<IActionResult> AddCity(string name)
        {
            if (string.IsNullOrEmpty(name))
                return Json(new { success = false, message = "اسم المدينة مطلوب." });

            var city = new City { Name = name };
            await _cityRepository.AddAsync(city);
            return Json(new { success = true, message = "تم إضافة المدينة بنجاح." });
        }

        [HttpPost("AddNeighborhood")]
        public async Task<IActionResult> AddNeighborhood(string name, int cityId)
        {
            if (string.IsNullOrEmpty(name) || cityId == 0)
                return Json(new { success = false, message = "اسم الحي والمدينة مطلوبان." });

            var neighborhood = new Neighborhood { Name = name, CityId = cityId };
            await _neighborhoodRepository.AddAsync(neighborhood);
            return Json(new { success = true, message = "تم إضافة الحي بنجاح." });
        }

        [HttpPost("UpdateCity")]
        public async Task<IActionResult> UpdateCity(int id, string name)
        {
            if (string.IsNullOrEmpty(name))
                return Json(new { success = false, message = "اسم المدينة مطلوب." });

            var city = await _cityRepository.GetByIdAsync(id);
            if (city == null)
                return Json(new { success = false, message = "المدينة غير موجودة." });

            city.Name = name;
            await _cityRepository.UpdateAsync(city);
            return Json(new { success = true, message = "تم تعديل المدينة بنجاح." });
        }

        [HttpPost("UpdateNeighborhood")]
        public async Task<IActionResult> UpdateNeighborhood(int id, string name)
        {
            if (string.IsNullOrEmpty(name))
                return Json(new { success = false, message = "اسم الحي مطلوب." });

            var neighborhood = await _neighborhoodRepository.GetByIdAsync(id);
            if (neighborhood == null)
                return Json(new { success = false, message = "الحي غير موجود." });

            neighborhood.Name = name;
            await _neighborhoodRepository.UpdateAsync(neighborhood);
            return Json(new { success = true, message = "تم تعديل الحي بنجاح." });
        }

        [HttpPost("DeleteCity")]
        public async Task<IActionResult> DeleteCity(int id)
        {
            var city = await _cityRepository.GetByIdAsync(id);
            if (city == null)
                return Json(new { success = false, message = "المدينة غير موجودة." });

            await _cityRepository.DeleteAsync(id);
            return Json(new { success = true, message = "تم حذف المدينة بنجاح." });
        }

        [HttpPost("DeleteNeighborhood")]
        public async Task<IActionResult> DeleteNeighborhood(int id)
        {
            var neighborhood = await _neighborhoodRepository.GetByIdAsync(id);
            if (neighborhood == null)
                return Json(new { success = false, message = "الحي غير موجود." });

            await _neighborhoodRepository.DeleteAsync(id);
            return Json(new { success = true, message = "تم حذف الحي بنجاح." });
        }
    }
}