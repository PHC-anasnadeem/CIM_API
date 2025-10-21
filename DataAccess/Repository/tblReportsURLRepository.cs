using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblReportsURLRepository : BaseRepository<tblReportsURL>, ItblReportsURLRepository
{
 public tblReportsURLRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
