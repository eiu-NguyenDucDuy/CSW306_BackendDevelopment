using BookManagement.Data;
using BookManagement.Requirements;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace BookManagement.Handlers
{
    public class MinimumMembershipHandler : AuthorizationHandler<MinimumMembershipRequirement>
    {
        private readonly AppDbContext _context;

        public MinimumMembershipHandler(AppDbContext context)
        {
            _context = context;
        }

        protected override Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            MinimumMembershipRequirement requirement)
        {
            var email = context.User.FindFirst(ClaimTypes.Name)?.Value;

            if (email == null) return Task.CompletedTask;

            var user = _context.Users
                .FirstOrDefault(u => u.Email == email);

            if (user == null) return Task.CompletedTask;

            var days = (DateTime.Now - user.CreatedDate).TotalDays;

            if (days >= requirement.MinimumDays)
            {
                context.Succeed(requirement);
            }

            return Task.CompletedTask;
        }
    }
}
