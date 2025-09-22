using Darbelmarefa.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Darbelmarefa.Repositories
{
    public interface IStageRepository
    {
        Task<IEnumerable<Stage>> GetAllAsync();
        Task<Stage> GetByIdAsync(int id);
        Task AddAsync(Stage stage);
        Task UpdateAsync(Stage stage);
        Task DeleteAsync(int id);
    }
}