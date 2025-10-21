using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblMobileRoleRepository : BaseRepository<tblMobileRole>, ItblMobileRoleRepository
{
 public tblMobileRoleRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
