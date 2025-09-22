using Microsoft.EntityFrameworkCore;
using Darbelmarefa.Models;

namespace Darbelmarefa.Data
{
    public static class ApplicationDbContextSeed
    {
        public static void Seed(ApplicationDbContext context)
        {
            if (!context.Stages.Any())
            {
                var stages = new[]
                {
                    new Stage { Name = "ابتدائي" },
                    new Stage { Name = "متوسط" },
                    new Stage { Name = "ثانوي" },
                    new Stage { Name = "دولي" },
                    new Stage { Name = "قياس" },
                    new Stage { Name = "جامعة" },
                    new Stage { Name = "تطوير مهارات" }
                };
                context.Stages.AddRange(stages);
                context.SaveChanges();

                var subjects = new[]
                {
                    new Subject { Name = "رياضيات", StageId = stages[0].Id },
                    new Subject { Name = "علوم", StageId = stages[0].Id },
                    new Subject { Name = "لغة عربية", StageId = stages[0].Id },
                     new Subject { Name = "رياضيات", StageId = stages[1].Id },
                    new Subject { Name = "علوم", StageId = stages[1].Id },
                    new Subject { Name = "لغة عربية", StageId = stages[1].Id },
                     new Subject { Name = "رياضيات", StageId = stages[2].Id },
                    new Subject { Name = "علوم", StageId = stages[2].Id },
                    new Subject { Name = "لغة عربية", StageId = stages[2].Id }
                    // أضف المزيد حسب الحاجة
                };
                context.Subjects.AddRange(subjects);
                context.SaveChanges();

                var cities = new[]
                {
                    new City { Name = "الرياض" },
                    new City { Name = "جدة" }
                };
                context.Cities.AddRange(cities);
                context.SaveChanges();

                var neighborhoods = new[]
                {
                    new Neighborhood { Name = "الملز", CityId = cities[0].Id },
                    new Neighborhood { Name = "النخيل", CityId = cities[0].Id }
                };
                context.Neighborhoods.AddRange(neighborhoods);
                context.SaveChanges();
            }
            if (!context.Services.Any())
            {
                var services = new[]
                {
                    new Service { Name = "شرح ومتابعة الدروس", IsDefault = true },
                    new Service { Name = "المساعدة في حل الواجبات", IsDefault = true },
                    new Service { Name = "التدريب على الاختبارات", IsDefault = true },
                    new Service { Name = "حصص تفاعلية", IsDefault = true },
                    new Service { Name = "تعليم النطق الصحيح", IsDefault = false }, // يمكن ربطها بمواد محددة لاحقًا
                };
                context.Services.AddRange(services);
                context.SaveChanges();
            }
        }
    }
}