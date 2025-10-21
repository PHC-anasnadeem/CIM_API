using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class latestStatuRepository : BaseRepository<latestStatu>, IlatestStatuRepository
{
 public latestStatuRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
