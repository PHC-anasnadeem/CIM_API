using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetAggregatedPlan_TeamWiseCounts_BKP_03APR2024Repository : BaseRepository<vw_GetAggregatedPlan_TeamWiseCounts_BKP_03APR2024>, Ivw_GetAggregatedPlan_TeamWiseCounts_BKP_03APR2024Repository
{
 public vw_GetAggregatedPlan_TeamWiseCounts_BKP_03APR2024Repository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
