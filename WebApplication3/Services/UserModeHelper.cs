using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace DharmaPatro.Services
{
    public static class UserModeHelper
    {
        public const string SessionKey = "AsUser";

        public static void EnterUserMode(IHttpContextAccessor accessor) => EnterUserMode(accessor.HttpContext);
        public static void EnterUserMode(HttpContext context) => context.Session.SetInt32(SessionKey, 1);

        public static void ExitUserMode(IHttpContextAccessor accessor) => ExitUserMode(accessor.HttpContext);
        public static void ExitUserMode(HttpContext context) => context.Session.Remove(SessionKey);

        public static bool IsInUserMode(HttpContext context)
        {
            return context.Session.GetInt32(SessionKey) == 1;
        }

        /// <summary>
        /// True when the current principal may use User features: the User role always can;
        /// a Pandit must explicitly switch into "Use as a User" mode. SuperAdmin/Admin work
        /// only in their own panel and do not get user-site features.
        /// </summary>
        public static bool CanUseUserFeatures(ClaimsPrincipal user, HttpContext context)
        {
            if (user.IsInRole("User")) return true;
            if (user.IsInRole("Pandit")) return IsInUserMode(context);
            return false;
        }
    }
}
