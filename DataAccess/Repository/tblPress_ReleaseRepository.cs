using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblPress_ReleaseRepository : BaseRepository<tblPress_Release>, ItblPress_ReleaseRepository
{
 public tblPress_ReleaseRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
