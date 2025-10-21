using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblBOCFinalActionRepository : BaseRepository<tblBOCFinalAction>, ItblBOCFinalActionRepository
{
 public tblBOCFinalActionRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
