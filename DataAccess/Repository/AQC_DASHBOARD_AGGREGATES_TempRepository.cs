using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class AQC_DASHBOARD_AGGREGATES_TempRepository : BaseRepository<AQC_DASHBOARD_AGGREGATES_Temp>, IAQC_DASHBOARD_AGGREGATES_TempRepository
{
 public AQC_DASHBOARD_AGGREGATES_TempRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
