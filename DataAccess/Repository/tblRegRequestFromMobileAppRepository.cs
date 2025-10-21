using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblRegRequestFromMobileAppRepository : BaseRepository<tblRegRequestFromMobileApp>, ItblRegRequestFromMobileAppRepository
{
 public tblRegRequestFromMobileAppRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
