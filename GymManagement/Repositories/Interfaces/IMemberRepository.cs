using GymManagement.Entities;

namespace GymManagement.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        public Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct);
    }
}
