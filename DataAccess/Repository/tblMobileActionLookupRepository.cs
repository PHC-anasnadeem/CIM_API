using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblMobileActionLookupRepository : BaseRepository<tblMobileActionLookup>, ItblMobileActionLookupRepository
{
 public tblMobileActionLookupRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
