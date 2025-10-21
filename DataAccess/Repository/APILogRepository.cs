using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class APILogRepository : BaseRepository<APILog>, IAPILogRepository
{
 public APILogRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
