using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblNewsSourceRepository : BaseRepository<tblNewsSource>, ItblNewsSourceRepository
{
 public tblNewsSourceRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
