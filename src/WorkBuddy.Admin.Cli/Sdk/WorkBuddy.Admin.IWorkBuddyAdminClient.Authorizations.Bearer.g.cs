
#nullable enable

namespace WorkBuddy.Admin
{
    public partial interface IWorkBuddyAdminClient
    {
        /// <summary>
        /// Authorize using bearer authentication.
        /// </summary>
        /// <param name="apiKey"></param>

        public void AuthorizeUsingBearer(
            string apiKey);
    }
}