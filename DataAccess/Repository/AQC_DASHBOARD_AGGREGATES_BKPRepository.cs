using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class AQC_DASHBOARD_AGGREGATES_BKPRepository : BaseRepository<AQC_DASHBOARD_AGGREGATES_BKP>, IAQC_DASHBOARD_AGGREGATES_BKPRepository
{
 public AQC_DASHBOARD_AGGREGATES_BKPRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
