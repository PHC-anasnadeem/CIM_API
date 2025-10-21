using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblCounselRepository : BaseRepository<tblCounsel>, ItblCounselRepository
{
 public tblCounselRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
