using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblJobRepository : BaseRepository<tblJob>, ItblJobRepository
{
 public tblJobRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
