using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblcomplaint_multipleFollowUPRepository : BaseRepository<tblcomplaint_multipleFollowUP>, Itblcomplaint_multipleFollowUPRepository
{
 public tblcomplaint_multipleFollowUPRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
