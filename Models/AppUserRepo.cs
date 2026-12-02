using System.Security.Claims;
using SP26ConcertClassLibraryEdwards;
using SP26ConcertMVCEdwards.Data;

namespace SP26ConcertMVCEdwards.Models
{
    public class AppUserRepo : IAppUserRepo
    {
        private IHttpContextAccessor httpContextAccessor;
        private ApplicationDbContext database;

        public AppUserRepo(IHttpContextAccessor accessor, ApplicationDbContext dbContext)
        {
            this.httpContextAccessor = accessor;
            this.database = dbContext;
        }
        public AppUser GetCurrentAppUser()
        {
            string id = this.httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
            return this.database.AppUsers.Find(id);
        }
    }
}
