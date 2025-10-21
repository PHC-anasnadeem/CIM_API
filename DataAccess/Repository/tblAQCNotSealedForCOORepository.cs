using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblAQCNotSealedForCOORepository : BaseRepository<tblAQCNotSealedForCOO>, ItblAQCNotSealedForCOORepository
{
 public tblAQCNotSealedForCOORepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
