using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblMobileUserRoleRepository : BaseRepository<tblMobileUserRole>, ItblMobileUserRoleRepository
{
 public tblMobileUserRoleRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
