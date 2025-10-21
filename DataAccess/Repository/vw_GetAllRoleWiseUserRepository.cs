using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetAllRoleWiseUserRepository : BaseRepository<vw_GetAllRoleWiseUser>, Ivw_GetAllRoleWiseUserRepository
{
 public vw_GetAllRoleWiseUserRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
