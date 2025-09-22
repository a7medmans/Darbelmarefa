using Darbelmarefa.Data;
using Darbelmarefa.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Darbelmarefa.Repositories
{
    public class StageRepository : IStageRepository
    {
        private readonly ApplicationDbContext _context;

        public StageRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Stage>> GetAllAsync()
        {
            return await _context.Stages.ToListAsync();
        }

        public async Task<Stage> GetByIdAsync(int id)
        {
            return await _context.Stages.FindAsync(id);
        }

        public async Task AddAsync(Stage stage)
        {
            _context.Stages.Add(stage);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Stage stage)
        {
            _context.Stages.Update(stage);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var stage = await _context.Stages.FindAsync(id);
            if (stage != null)
            {
                _context.Stages.Remove(stage);
                await _context.SaveChangesAsync();
            }
        }
    }
}