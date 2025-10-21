using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class AQC_DASHBOARD_AGGREGATESRepository : BaseRepository<AQC_DASHBOARD_AGGREGATES>, IAQC_DASHBOARD_AGGREGATESRepository
{
 public AQC_DASHBOARD_AGGREGATESRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
