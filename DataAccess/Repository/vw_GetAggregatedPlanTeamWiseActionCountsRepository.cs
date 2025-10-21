using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetAggregatedPlanTeamWiseActionCountsRepository : BaseRepository<vw_GetAggregatedPlanTeamWiseActionCounts>, Ivw_GetAggregatedPlanTeamWiseActionCountsRepository
{
 public vw_GetAggregatedPlanTeamWiseActionCountsRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
