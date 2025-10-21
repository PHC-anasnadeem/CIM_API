using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblVideoGalleryRepository : BaseRepository<tblVideoGallery>, ItblVideoGalleryRepository
{
 public tblVideoGalleryRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
