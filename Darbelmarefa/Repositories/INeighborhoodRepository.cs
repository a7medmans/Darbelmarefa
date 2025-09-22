using Darbelmarefa.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Darbelmarefa.Repositories
{
    public interface INeighborhoodRepository
    {
        Task<IEnumerable<Neighborhood>> GetAllAsync();
        Task<Neighborhood> GetByIdAsync(int id);
        Task AddAsync(Neighborhood neighborhood);
        Task UpdateAsync(Neighborhood neighborhood);
        Task DeleteAsync(int id);
        Task<IEnumerable<Neighborhood>> GetByCityIdAsync(int cityId); // إضافة الدالة الجديدة
    }
}