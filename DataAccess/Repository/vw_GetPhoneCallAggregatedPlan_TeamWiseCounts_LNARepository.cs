using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetPhoneCallAggregatedPlan_TeamWiseCounts_LNARepository : BaseRepository<vw_GetPhoneCallAggregatedPlan_TeamWiseCounts_LNA>, Ivw_GetPhoneCallAggregatedPlan_TeamWiseCounts_LNARepository
{
 public vw_GetPhoneCallAggregatedPlan_TeamWiseCounts_LNARepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
