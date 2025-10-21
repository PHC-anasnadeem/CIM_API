using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblComplaint_MultiRecRepository : BaseRepository<tblComplaint_MultiRec>, ItblComplaint_MultiRecRepository
{
 public tblComplaint_MultiRecRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
