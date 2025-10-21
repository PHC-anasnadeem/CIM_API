using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetLatestVisitStatusRepository : BaseRepository<vw_GetLatestVisitStatus>, Ivw_GetLatestVisitStatusRepository
{
 public vw_GetLatestVisitStatusRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
