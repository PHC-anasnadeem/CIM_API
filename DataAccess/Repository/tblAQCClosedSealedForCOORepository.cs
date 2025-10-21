using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblAQCClosedSealedForCOORepository : BaseRepository<tblAQCClosedSealedForCOO>, ItblAQCClosedSealedForCOORepository
{
 public tblAQCClosedSealedForCOORepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
