using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblMobileUserRepository : BaseRepository<tblMobileUser>, ItblMobileUserRepository
{
 public tblMobileUserRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
