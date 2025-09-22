using Microsoft.AspNetCore.Mvc;
using Darbelmarefa.Repositories;
using Darbelmarefa.Models;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Darbelmarefa.Controllers
{
    [Route("Admin/Services")]
    public class ServicesController : Controller
    {
        private readonly IServiceRepository _serviceRepository;
        private readonly ISubjectRepository _subjectRepository;
        private readonly IStageRepository _stageRepository;

        public ServicesController(IServiceRepository serviceRepository, ISubjectRepository subjectRepository, IStageRepository stageRepository)
        {
            _serviceRepository = serviceRepository;
            _subjectRepository = subjectRepository;
            _stageRepository = stageRepository;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var services = await _serviceRepository.GetAllAsync();
            var subjects = await _subjectRepository.GetAllAsync();
            var stages = await _stageRepository.GetAllAsync();
            ViewBag.Services = services;
            ViewBag.Subjects = subjects;
            ViewBag.Stages = stages;
            return View();
        }

        [HttpPost("AddService")]
        public async Task<IActionResult> AddService(string name, int? subjectId, int? stageId, bool isDefault)
        {
            if (string.IsNullOrEmpty(name))
                return Json(new { success = false, message = "اسم الخدمة مطلوب." });

            var service = new Service { Name = name, SubjectId = subjectId, StageId = stageId, IsDefault = isDefault };
            await _serviceRepository.AddAsync(service);
            return Json(new { success = true, message = "تم إضافة الخدمة بنجاح." });
        }

        [HttpPost("UpdateService")]
        public async Task<IActionResult> UpdateService(int id, string name)
        {
            if (string.IsNullOrEmpty(name))
                return Json(new { success = false, message = "اسم الخدمة مطلوب." });

            var service = await _serviceRepository.GetByIdAsync(id);
            if (service == null)
                return Json(new { success = false, message = "الخدمة غير موجودة." });

            service.Name = name;
            await _serviceRepository.UpdateAsync(service);
            return Json(new { success = true, message = "تم تعديل الخدمة بنجاح." });
        }

        [HttpPost("DeleteService")]
        public async Task<IActionResult> DeleteService(int id)
        {
            var service = await _serviceRepository.GetByIdAsync(id);
            if (service == null)
                return Json(new { success = false, message = "الخدمة غير موجودة." });

            await _serviceRepository.DeleteAsync(id);
            return Json(new { success = true, message = "تم حذف الخدمة بنجاح." });
        }
    }
}