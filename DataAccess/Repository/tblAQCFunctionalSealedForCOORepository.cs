using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblAQCFunctionalSealedForCOORepository : BaseRepository<tblAQCFunctionalSealedForCOO>, ItblAQCFunctionalSealedForCOORepository
{
 public tblAQCFunctionalSealedForCOORepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
