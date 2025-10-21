using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblLicenseCOODashboardRepository : BaseRepository<tblLicenseCOODashboard>, ItblLicenseCOODashboardRepository
{
 public tblLicenseCOODashboardRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
