using Darbelmarefa.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Darbelmarefa.Repositories
{
    public interface IServiceRepository
    {
        Task<IEnumerable<Service>> GetBySubjectIdAsync(int subjectId);
        Task<IEnumerable<Service>> GetByStageIdAsync(int stageId);
        Task<IEnumerable<Service>> GetDefaultServicesAsync();
        Task AddAsync(Service service);
        Task UpdateAsync(Service service);
        Task DeleteAsync(int id);
        Task<IEnumerable<Service>> GetAllAsync();
        Task<Service> GetByIdAsync(int id); // إضافة الدالة
    }
}