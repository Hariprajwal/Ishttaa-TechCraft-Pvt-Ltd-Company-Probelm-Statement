using BugTracker.Application.Dtos;
using BugTracker.Core.Enums;

namespace BugTracker.Application.Interfaces
{
    // Interface for the bug service, providing business logic.
    public interface IBugService
    {
        Task<IEnumerable<BugDto>> GetAllBugsAsync(string? search, string? status);
        Task<BugDto?> GetBugByIdAsync(int id);
        Task<BugDto> CreateBugAsync(CreateBugDto createBugDto);
        Task UpdateBugAsync(int id, UpdateBugDto updateBugDto);
        Task DeleteBugAsync(int id);
    }
}
