using Microsoft.AspNetCore.Mvc;
using Darbelmarefa.Repositories;
using Darbelmarefa.Models;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;

namespace Darbelmarefa.Controllers
{
    [Route("Admin/StagesAndSubjects")]
    public class StagesAndSubjectsController : Controller
    {
        private readonly IStageRepository _stageRepository;
        private readonly ISubjectRepository _subjectRepository;

        public StagesAndSubjectsController(IStageRepository stageRepository, ISubjectRepository subjectRepository)
        {
            _stageRepository = stageRepository;
            _subjectRepository = subjectRepository;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string searchTerm = "")
        {
            var allStages = await _stageRepository.GetAllAsync();
            var allSubjects = await _subjectRepository.GetAllAsync();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                // تصفية المراحل بناءً على اسم المرحلة
                var filteredStages = allStages.Where(s => s.Name.Contains(searchTerm)).ToList();
                var matchedSubjects = allSubjects.Where(s => s.Name.Contains(searchTerm)).ToList();

                if (matchedSubjects.Any())
                {
                    // إذا كان هناك مواد مطابقة، احصل على المراحل المرتبطة بها فقط
                    var stageIdsFromSubjects = matchedSubjects.Select(s => s.StageId).Distinct().ToList();
                    allStages = allStages.Where(s => stageIdsFromSubjects.Contains(s.Id)).ToList();
                    allSubjects = matchedSubjects; // عرض المواد المطابقة فقط
                }
                else
                {
                    // إذا لم يكن هناك مواد مطابقة، تصفية المراحل فقط
                    allStages = filteredStages;
                    allSubjects = allSubjects.Where(s => allStages.Select(st => st.Id).Contains(s.StageId)).ToList();
                }
            }

            // سجل تصحيح للتحقق من البيانات
            if (allStages == null || !allStages.Any())
            {
                System.Diagnostics.Debug.WriteLine("No stages found in allStages.");
            }
            if (allSubjects == null || !allSubjects.Any())
            {
                System.Diagnostics.Debug.WriteLine("No subjects found in allSubjects.");
            }

            ViewBag.Stages = allStages;
            ViewBag.Subjects = allSubjects;
            return View();
        }

        [HttpPost("AddStage")]
        public async Task<IActionResult> AddStage(string name)
        {
            if (string.IsNullOrEmpty(name))
                return Json(new { success = false, message = "اسم المرحلة مطلوب." });

            var stage = new Stage { Name = name };
            await _stageRepository.AddAsync(stage);
            return Json(new { success = true, message = "تم إضافة المرحلة بنجاح." });
        }

        [HttpPost("AddSubject")]
        public async Task<IActionResult> AddSubject(string name, int stageId)
        {
            if (string.IsNullOrEmpty(name) || stageId == 0)
                return Json(new { success = false, message = "اسم المادة ومرحلة مطلوبان." });

            var subject = new Subject { Name = name, StageId = stageId };
            await _subjectRepository.AddAsync(subject);
            return Json(new { success = true, message = "تم إضافة المادة بنجاح." });
        }

        [HttpPost("UpdateStage")]
        public async Task<IActionResult> UpdateStage(int id, string name)
        {
            if (string.IsNullOrEmpty(name))
                return Json(new { success = false, message = "اسم المرحلة مطلوب." });

            var stage = await _stageRepository.GetByIdAsync(id);
            if (stage == null)
                return Json(new { success = false, message = "المرحلة غير موجودة." });

            stage.Name = name;
            await _stageRepository.UpdateAsync(stage);
            return Json(new { success = true, message = "تم تعديل المرحلة بنجاح." });
        }

        [HttpPost("UpdateSubject")]
        public async Task<IActionResult> UpdateSubject(int id, string name)
        {
            if (string.IsNullOrEmpty(name))
                return Json(new { success = false, message = "اسم المادة مطلوب." });

            var subject = await _subjectRepository.GetByIdAsync(id);
            if (subject == null)
                return Json(new { success = false, message = "المادة غير موجودة." });

            subject.Name = name;
            await _subjectRepository.UpdateAsync(subject);
            return Json(new { success = true, message = "تم تعديل المادة بنجاح." });
        }

        [HttpPost("DeleteStage")]
        public async Task<IActionResult> DeleteStage(int id)
        {
            var stage = await _stageRepository.GetByIdAsync(id);
            if (stage == null)
                return Json(new { success = false, message = "المرحلة غير موجودة." });

            await _stageRepository.DeleteAsync(id);
            return Json(new { success = true, message = "تم حذف المرحلة بنجاح." });
        }

        [HttpPost("DeleteSubject")]
        public async Task<IActionResult> DeleteSubject(int id)
        {
            var subject = await _subjectRepository.GetByIdAsync(id);
            if (subject == null)
                return Json(new { success = false, message = "المادة غير موجودة." });

            await _subjectRepository.DeleteAsync(id);
            return Json(new { success = true, message = "تم حذف المادة بنجاح." });
        }
    }
}