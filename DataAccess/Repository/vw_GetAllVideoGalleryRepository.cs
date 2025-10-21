using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetAllVideoGalleryRepository : BaseRepository<vw_GetAllVideoGallery>, Ivw_GetAllVideoGalleryRepository
{
 public vw_GetAllVideoGalleryRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
