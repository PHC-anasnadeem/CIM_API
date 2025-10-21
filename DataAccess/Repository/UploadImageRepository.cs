using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class UploadImageRepository : BaseRepository<UploadImage>, IUploadImageRepository
{
 public UploadImageRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
