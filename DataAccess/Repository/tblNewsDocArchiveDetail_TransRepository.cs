using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblNewsDocArchiveDetail_TransRepository : BaseRepository<tblNewsDocArchiveDetail_Trans>, ItblNewsDocArchiveDetail_TransRepository
{
 public tblNewsDocArchiveDetail_TransRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
