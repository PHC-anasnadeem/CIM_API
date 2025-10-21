using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblNewsEventsMonthRepository : BaseRepository<tblNewsEventsMonth>, ItblNewsEventsMonthRepository
{
 public tblNewsEventsMonthRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
