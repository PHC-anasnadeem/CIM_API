using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class AQC_DASHBOARD_AGGREGATES_StagingRepository : BaseRepository<AQC_DASHBOARD_AGGREGATES_Staging>, IAQC_DASHBOARD_AGGREGATES_StagingRepository
{
 public AQC_DASHBOARD_AGGREGATES_StagingRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
