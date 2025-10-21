using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblQuackSealed_WebRepository : BaseRepository<tblQuackSealed_Web>, ItblQuackSealed_WebRepository
{
 public tblQuackSealed_WebRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
