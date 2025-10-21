using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblQuackSourceRepository : BaseRepository<tblQuackSource>, ItblQuackSourceRepository
{
 public tblQuackSourceRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
