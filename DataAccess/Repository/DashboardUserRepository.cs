using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class DashboardUserRepository : BaseRepository<DashboardUser>, IDashboardUserRepository
{
 public DashboardUserRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
