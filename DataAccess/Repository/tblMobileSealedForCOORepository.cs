using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblMobileSealedForCOORepository : BaseRepository<tblMobileSealedForCOO>, ItblMobileSealedForCOORepository
{
 public tblMobileSealedForCOORepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
