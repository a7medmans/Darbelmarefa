using Darbelmarefa.Data;
using Darbelmarefa.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Darbelmarefa.Repositories
{
    public class NeighborhoodRepository : INeighborhoodRepository
    {
        private readonly ApplicationDbContext _context;

        public NeighborhoodRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Neighborhood>> GetAllAsync()
        {
            return await _context.Neighborhoods.ToListAsync();
        }

        public async Task<Neighborhood> GetByIdAsync(int id)
        {
            return await _context.Neighborhoods.FindAsync(id);
        }

        public async Task AddAsync(Neighborhood neighborhood)
        {
            _context.Neighborhoods.Add(neighborhood);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Neighborhood neighborhood)
        {
            _context.Neighborhoods.Update(neighborhood);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var neighborhood = await _context.Neighborhoods.FindAsync(id);
            if (neighborhood != null)
            {
                _context.Neighborhoods.Remove(neighborhood);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Neighborhood>> GetByCityIdAsync(int cityId)
        {
            return await _context.Neighborhoods
                .Where(n => n.CityId == cityId)
                .ToListAsync();
        }
    }
}