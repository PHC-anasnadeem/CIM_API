using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetAllActionWithUserRepository : BaseRepository<vw_GetAllActionWithUser>, Ivw_GetAllActionWithUserRepository
{
 public vw_GetAllActionWithUserRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
