using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_TestMobileUserRepository : BaseRepository<vw_TestMobileUser>, Ivw_TestMobileUserRepository
{
 public vw_TestMobileUserRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
