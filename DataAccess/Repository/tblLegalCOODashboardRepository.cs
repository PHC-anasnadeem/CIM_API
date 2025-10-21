using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblLegalCOODashboardRepository : BaseRepository<tblLegalCOODashboard>, ItblLegalCOODashboardRepository
{
 public tblLegalCOODashboardRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
