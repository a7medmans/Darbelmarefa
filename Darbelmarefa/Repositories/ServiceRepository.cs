using Darbelmarefa.Data;
using Darbelmarefa.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace Darbelmarefa.Repositories
{
    public class ServiceRepository : IServiceRepository
    {
        private readonly ApplicationDbContext _context;

        public ServiceRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Service>> GetBySubjectIdAsync(int subjectId)
        {
            return await _context.Services
                .Where(s => s.SubjectId == subjectId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Service>> GetByStageIdAsync(int stageId)
        {
            return await _context.Services
                .Where(s => s.StageId == stageId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Service>> GetDefaultServicesAsync()
        {
            return await _context.Services
                .Where(s => s.IsDefault)
                .ToListAsync();
        }

        public async Task AddAsync(Service service)
        {
            _context.Services.Add(service);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Service service)
        {
            _context.Services.Update(service);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var service = await _context.Services.FindAsync(id);
            if (service != null)
            {
                _context.Services.Remove(service);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Service>> GetAllAsync()
        {
            return await _context.Services.ToListAsync();
        }

        public async Task<Service> GetByIdAsync(int id)
        {
            return await _context.Services.FindAsync(id);
        }
    }
}