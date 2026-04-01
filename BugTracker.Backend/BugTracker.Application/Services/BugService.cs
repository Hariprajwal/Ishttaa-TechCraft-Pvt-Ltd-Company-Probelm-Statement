using BugTracker.Application.Dtos;
using BugTracker.Application.Interfaces;
using BugTracker.Core.Entities;
using BugTracker.Core.Interfaces;
using BugTracker.Core.Enums;

namespace BugTracker.Application.Services
{
    // The service that the API will call. It sits between the API and the data layer.
    public class BugService : IBugService
    {
        private readonly IBugRepository _repository;

        public BugService(IBugRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<BugDto>> GetAllBugsAsync(string? search, string? status)
        {
            var bugs = await _repository.GetAllAsync(search, status);
            return bugs.Select(b => MapToDto(b));
        }

        public async Task<BugDto?> GetBugByIdAsync(int id)
        {
            var bug = await _repository.GetByIdAsync(id);
            return bug != null ? MapToDto(bug) : null;
        }

        public async Task<BugDto> CreateBugAsync(CreateBugDto dto)
        {
            var bug = new Bug
            {
                Title = dto.Title,
                Description = dto.Description,
                Status = dto.Status,
                CreatedDate = DateTime.UtcNow,
                UpdatedDate = DateTime.UtcNow
            };

            var createdBug = await _repository.CreateAsync(bug);
            return MapToDto(createdBug);
        }

        public async Task UpdateBugAsync(int id, UpdateBugDto dto)
        {
            var existingBug = await _repository.GetByIdAsync(id);
            if (existingBug != null)
            {
                existingBug.Title = dto.Title;
                existingBug.Description = dto.Description;
                existingBug.Status = dto.Status;
                existingBug.UpdatedDate = DateTime.UtcNow;

                await _repository.UpdateAsync(existingBug);
            }
        }

        public async Task DeleteBugAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }

        // Helper method to convert an Entity to a DTO.
        private BugDto MapToDto(Bug bug)
        {
            return new BugDto
            {
                Id = bug.Id,
                Title = bug.Title,
                Description = bug.Description,
                Status = bug.Status,
                CreatedDate = bug.CreatedDate,
                UpdatedDate = bug.UpdatedDate
            };
        }
    }
}
