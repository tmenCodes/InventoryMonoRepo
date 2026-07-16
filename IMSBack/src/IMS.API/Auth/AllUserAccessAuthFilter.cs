using Hangfire.Dashboard;

namespace IMS.API.Auth
{
    // NOTE - BS - For debugging purposes only
    public class AllUserAccessAuthFilter : IDashboardAuthorizationFilter
    {
        public bool Authorize(DashboardContext context)
        {
            return true;
        }
    }
}
