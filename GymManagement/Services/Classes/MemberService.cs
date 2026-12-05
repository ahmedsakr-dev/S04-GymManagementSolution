using GymManagement.Repositories.Interfaces;
using GymManagement.Services.Interfaces;
using GymManagement.ViewModels.Members;

namespace GymManagement.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;

        public MemberService(IMemberRepository memberRepository)
        {
            _memberRepository = memberRepository;
        }
        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct)
        {
            var members = await _memberRepository.GetAllAsync(ct);
            var membersViewModel = members.Select((m) => new MemberViewModel
            {
                Id = m.Id,
                Name = m.Name,
                Email = m.Email,
                Phone = m.Phone,
                Gender = m.Gender.ToString()
            });
            return membersViewModel;
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int MemberId, CancellationToken ct)
        {
            var now = DateTime.Now;
            var member = await _memberRepository.GetMemberWithCurrentOrUpcomingMembershipAsync(MemberId, now, ct);
            if (member == null)
            {
                return null;
            }
            var membership = member.MemberSubscriptions.FirstOrDefault();
            var memberDetailsViewModel = new MemberDetailsViewModel
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString(),
                DateOfBirth = member.DateOfBirth.ToString(),
                Address = $"{member.Address.BuildingNumber} - {member.Address.street} - {member.Address.City}",
                PlanName = membership?.Plan.Name,
                MembershipStatus = membership is null ?
                null :
                membership?.StartDate <= now ? "Active" : "Upcoming",
                MembershipStartDate = membership?.StartDate.ToShortDateString(),
                MembershipEndDate = membership?.EndDate.ToShortDateString(),

            };
            return memberDetailsViewModel;
        }
    }
}
