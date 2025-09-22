using Darbelmarefa.Models;
using Darbelmarefa.Repositories;
using Darbelmarefa.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Darbelmarefa.Controllers
{
    [Route("Admin")]
    //[Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IRequestRepository _requestRepository;
        private readonly ICityRepository _cityRepository;
        private readonly INeighborhoodRepository _neighborhoodRepository;

        public AdminController(IRequestRepository requestRepository, ICityRepository cityRepository, INeighborhoodRepository neighborhoodRepository)
        {
            _requestRepository = requestRepository;
            _cityRepository = cityRepository;
            _neighborhoodRepository = neighborhoodRepository;
        }

        [HttpGet("Requests")]
        public async Task<IActionResult> Requests()
        {
            var requests = await _requestRepository.GetAllAsync();
            var requestViewModels = new List<RequestViewModel>();
            foreach (var request in requests)
            {
                var city = await _cityRepository.GetByIdAsync(request.CityId);
                var neighborhood = await _neighborhoodRepository.GetByIdAsync(request.NeighborhoodId);
                requestViewModels.Add(new RequestViewModel
                {
                    Id = request.Id,
                    PhoneNumber = request.PhoneNumber,
                    CityName = city?.Name ?? "غير معروف",
                    NeighborhoodName = neighborhood?.Name ?? "غير معروف",
                    Subject = request.Subject,
                    Stage = request.Stage,
                    GenderPreference = request.GenderPreference,
                    CreatedDate = request.CreatedDate,
                    Status = request.Status
                });
            }
            return View(requestViewModels);
        }

        [HttpPost("UpdateStatus")]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            var request = await _requestRepository.GetByIdAsync(id);
            if (request == null)
            {
                return Json(new { success = false, message = "الطلب غير موجود." });
            }

            request.Status = status;
            await _requestRepository.UpdateAsync(request);
            return Json(new { success = true, message = "تم تحديث الحالة بنجاح." });
        }

        [HttpGet("GetFilteredRequests")]
        public async Task<IActionResult> GetFilteredRequests(string status, DateTime? fromDate, DateTime? toDate, string searchTerm)
        {
            var requests = await _requestRepository.GetAllAsync();

            if (!string.IsNullOrEmpty(status))
            {
                requests = requests.Where(r => r.Status == status).ToList();
            }

            if (fromDate.HasValue)
            {
                requests = requests.Where(r => r.CreatedDate >= fromDate.Value).ToList();
            }

            if (toDate.HasValue)
            {
                requests = requests.Where(r => r.CreatedDate <= toDate.Value).ToList();
            }

            if (!string.IsNullOrEmpty(searchTerm))
            {
                requests = requests.Where(r => r.PhoneNumber.Contains(searchTerm) || r.Subject.Contains(searchTerm) || r.Stage.Contains(searchTerm)).ToList();
            }

            var requestViewModels = new List<RequestViewModel>();
            foreach (var request in requests)
            {
                var city = await _cityRepository.GetByIdAsync(request.CityId);
                var neighborhood = await _neighborhoodRepository.GetByIdAsync(request.NeighborhoodId);
                requestViewModels.Add(new RequestViewModel
                {
                    Id = request.Id,
                    PhoneNumber = request.PhoneNumber,
                    CityName = city?.Name ?? "غير معروف",
                    NeighborhoodName = neighborhood?.Name ?? "غير معروف",
                    Subject = request.Subject,
                    Stage = request.Stage,
                    GenderPreference = request.GenderPreference,
                    CreatedDate = request.CreatedDate,
                    Status = request.Status
                });
            }

            return Json(requestViewModels);
        }
    }
}