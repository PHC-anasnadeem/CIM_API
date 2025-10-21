using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetAggregatedPlan_TeamWiseCountsRepository : BaseRepository<vw_GetAggregatedPlan_TeamWiseCounts>, Ivw_GetAggregatedPlan_TeamWiseCountsRepository
{
 public vw_GetAggregatedPlan_TeamWiseCountsRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
