using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblNewsDocArchiveDetailRepository : BaseRepository<tblNewsDocArchiveDetail>, ItblNewsDocArchiveDetailRepository
{
 public tblNewsDocArchiveDetailRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
