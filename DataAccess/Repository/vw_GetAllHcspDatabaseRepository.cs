using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetAllHcspDatabaseRepository : BaseRepository<vw_GetAllHcspDatabase>, Ivw_GetAllHcspDatabaseRepository
{
 public vw_GetAllHcspDatabaseRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
