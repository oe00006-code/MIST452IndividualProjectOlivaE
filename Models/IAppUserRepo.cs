using SP26ConcertClassLibraryEdwards;

namespace SP26ConcertMVCEdwards.Models
{
    public interface IAppUserRepo
    {
        public AppUser GetCurrentAppUser();
        
    }
}
