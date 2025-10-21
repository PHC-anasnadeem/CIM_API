using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblNewsEventRepository : BaseRepository<tblNewsEvent>, ItblNewsEventRepository
{
 public tblNewsEventRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
