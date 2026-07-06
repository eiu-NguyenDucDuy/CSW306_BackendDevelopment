using Microsoft.AspNetCore.Authorization;

namespace BookManagement.Requirements
{
    public class MinimumMembershipRequirement : IAuthorizationRequirement
    {
        public int MinimumDays { get; }
        public MinimumMembershipRequirement(int days) => MinimumDays = days;
    }
}
