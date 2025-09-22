using Darbelmarefa.Models;
using Darbelmarefa.Repositories;
using Darbelmarefa.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Linq;
using System.Threading.Tasks;

namespace Darbelmarefa.Controllers
{
    //[Authorize]
    public class HomeController : Controller
    {
        private readonly IStageRepository _stageRepository;
        private readonly ISubjectRepository _subjectRepository;
        private readonly ICityRepository _cityRepository;
        private readonly INeighborhoodRepository _neighborhoodRepository;
        private readonly IRequestRepository _requestRepository;
        private readonly IConfiguration _configuration;
        private readonly ILogger<HomeController> _logger;

        public HomeController(IStageRepository stageRepository,
                             ISubjectRepository subjectRepository,
                             ICityRepository cityRepository,
                             INeighborhoodRepository neighborhoodRepository,
                             IRequestRepository requestRepository,
                             IConfiguration configuration,
                             ILogger<HomeController> logger)
        {
            _stageRepository = stageRepository;
            _subjectRepository = subjectRepository;
            _cityRepository = cityRepository;
            _neighborhoodRepository = neighborhoodRepository;
            _requestRepository = requestRepository;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var model = new RequestViewModel
            {
                Stages = await _stageRepository.GetAllAsync(),
                CityId = null,
                NeighborhoodId = null
            };
            ViewBag.WhatsAppNumber = _configuration["WhatsApp:PhoneNumber"] ?? "+966501864439";
            if (!model.Stages.Any())
            {
                _logger.LogWarning("No stages found in Index action.");
            }
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> GetSubjects(int stageId)
        {
            var subjects = await _subjectRepository.GetByStageIdAsync(stageId);
            _logger.LogInformation("Fetched {Count} subjects for stageId {StageId}. Data: {Subjects}", subjects.Count(), stageId, string.Join(", ", subjects.Select(s => s.Name)));
            if (!subjects.Any())
            {
                _logger.LogWarning("No subjects found for stageId {StageId}", stageId);
                return Json(new { error = "لا توجد مواد متاحة لهذه المرحلة." });
            }
            return Json(subjects.Select(s => new { s.Id, s.Name }));
        }

        [HttpGet]
        public async Task<IActionResult> GetCities()
        {
            var cities = await _cityRepository.GetAllAsync();
            return Json(cities.Select(c => new { c.Id, c.Name }));
        }

        [HttpGet]
        public async Task<IActionResult> GetNeighborhoods(int cityId)
        {
            var neighborhoods = await _neighborhoodRepository.GetByCityIdAsync(cityId);
            return Json(neighborhoods.Select(n => new { n.Id, n.Name }));
        }

        [HttpPost]
        public async Task<IActionResult> SaveRequest([FromBody] RequestViewModel model)
        {
            _logger.LogInformation("Received SaveRequest with model: {Model}", JsonConvert.SerializeObject(model));

            if (model == null || string.IsNullOrEmpty(model.PhoneNumber) || string.IsNullOrEmpty(model.SelectedSubject) || string.IsNullOrEmpty(model.SelectedStage))
            {
                _logger.LogWarning("Invalid model data for SaveRequest.");
                return Json(new { success = false, message = "يرجى ملء جميع الحقول المطلوبة." });
            }

            // جلب أسماء المدينة والحي بناءً على CityId وNeighborhoodId
            string cityName = model.CityId.HasValue ? (await _cityRepository.GetByIdAsync(model.CityId.Value))?.Name : null;
            string neighborhoodName = model.NeighborhoodId.HasValue ? (await _neighborhoodRepository.GetByIdAsync(model.NeighborhoodId.Value))?.Name : null;

            var request = new Request
            {
                PhoneNumber = model.PhoneNumber,
                CityId = model.CityId ?? 0,
                NeighborhoodId = model.NeighborhoodId ?? 0,
                Subject = model.SelectedSubject,
                Stage = model.SelectedStage,
                GenderPreference = model.GenderPreference,
                CreatedDate = DateTime.Now,
                CityName = cityName, // تعيين الاسم
                NeighborhoodName = neighborhoodName // تعيين الاسم
            };

            try
            {
                await _requestRepository.AddAsync(request);
                _logger.LogInformation("Request saved successfully: {Request}", request);
                return Json(new { success = true, message = "تم حفظ الطلب بنجاح!", requestId = request.Id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving request to database: {Error}", ex.Message);
                return Json(new { success = false, message = "حدث خطأ أثناء حفظ الطلب. حاول مرة أخرى." });
            }
        }
    }
}