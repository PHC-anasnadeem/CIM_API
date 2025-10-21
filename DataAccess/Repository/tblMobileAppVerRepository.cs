using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblMobileAppVerRepository : BaseRepository<tblMobileAppVer>, ItblMobileAppVerRepository
{
 public tblMobileAppVerRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
