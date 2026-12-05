using GymManagement.ViewModels.Members;

namespace GymManagement.Services.Interfaces
{
    public interface IMemberService
    {
        public Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct);
        public Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int MemberId, CancellationToken ct);
    }
}
