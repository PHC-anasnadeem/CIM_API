using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblNewsEventsDetailRepository : BaseRepository<tblNewsEventsDetail>, ItblNewsEventsDetailRepository
{
 public tblNewsEventsDetailRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
