using BookManagement.Data;
using BookManagement.Requirements;
using Microsoft.AspNetCore.Authorization;

namespace BookManagement.Handlers
{
    public class MinimumMembershipHandler : AuthorizationHandler<MinimumMembershipRequirement>
    {
        private readonly AppDbContext _context;

        public MinimumMembershipHandler(AppDbContext context)
        {
            _context = context;
        }

        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, MinimumMembershipRequirement requirement)
        {
            var username = context.User.Identity?.Name;
            var user = _context.Users.FirstOrDefault(u => u.Fullname == username);

            if (user != null && user.CreatedDate <= DateTime.Now.AddDays(-requirement.MinimumDays))
            {
                context.Succeed(requirement);
            }

            return Task.CompletedTask;
        }
    }
}
