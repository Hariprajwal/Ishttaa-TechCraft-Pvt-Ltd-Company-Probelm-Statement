using BugTracker.Core.Entities;
using BugTracker.Core.Interfaces;
using BugTracker.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using BugTracker.Core.Enums;


namespace BugTracker.Infrastructure.Repositories
{
    // The implementation of the repository that uses EF Core.
    public class BugRepository : IBugRepository
    {
        private readonly BugTrackerDbContext _context;

        public BugRepository(BugTrackerDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Bug>> GetAllAsync(string? search, string? status)
        {
            var query = _context.Bugs.AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(b => b.Title.Contains(search) || b.Description.Contains(search));
            }

            if (!string.IsNullOrEmpty(status))
            {
                // Correct way to filter enums: Parse the string back to the enum type first.
                if (Enum.TryParse<BugStatus>(status, true, out var statusEnum))
                {
                    query = query.Where(b => b.Status == statusEnum);
                }
            }

            return await query.ToListAsync();
        }

        public async Task<Bug?> GetByIdAsync(int id)
        {
            return await _context.Bugs.FindAsync(id);
        }

        public async Task<Bug> CreateAsync(Bug bug)
        {
            _context.Bugs.Add(bug);
            await _context.SaveChangesAsync();
            return bug;
        }

        public async Task UpdateAsync(Bug bug)
        {
            _context.Entry(bug).State = EntityState.Modified;
            bug.UpdatedDate = DateTime.UtcNow; // Update updated time on every change
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var bug = await _context.Bugs.FindAsync(id);
            if (bug != null)
            {
                _context.Bugs.Remove(bug);
                await _context.SaveChangesAsync();
            }
        }
    }
}
