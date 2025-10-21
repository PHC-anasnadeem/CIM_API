using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblLegalDirectionAlert_TransRepository : BaseRepository<tblLegalDirectionAlert_Trans>, ItblLegalDirectionAlert_TransRepository
{
 public tblLegalDirectionAlert_TransRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
