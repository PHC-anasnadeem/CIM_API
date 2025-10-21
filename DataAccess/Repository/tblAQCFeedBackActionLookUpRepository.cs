using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblAQCFeedBackActionLookUpRepository : BaseRepository<tblAQCFeedBackActionLookUp>, ItblAQCFeedBackActionLookUpRepository
{
 public tblAQCFeedBackActionLookUpRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
