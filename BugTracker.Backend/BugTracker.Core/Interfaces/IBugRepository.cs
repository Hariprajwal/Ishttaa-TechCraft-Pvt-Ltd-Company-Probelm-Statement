using BugTracker.Core.Entities;

namespace BugTracker.Core.Interfaces
{
    // Interface defines the methods we need, but not how they work.
    // This allows us to swap databases easily in the future.
    public interface IBugRepository
    {
        Task<IEnumerable<Bug>> GetAllAsync(string? search, string? status);
        Task<Bug?> GetByIdAsync(int id);
        Task<Bug> CreateAsync(Bug bug);
        Task UpdateAsync(Bug bug);
        Task DeleteAsync(int id);
    }
}
