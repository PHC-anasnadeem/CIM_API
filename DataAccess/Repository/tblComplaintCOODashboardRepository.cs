using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblComplaintCOODashboardRepository : BaseRepository<tblComplaintCOODashboard>, ItblComplaintCOODashboardRepository
{
 public tblComplaintCOODashboardRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
