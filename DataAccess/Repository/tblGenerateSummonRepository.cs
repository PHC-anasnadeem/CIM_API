using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblGenerateSummonRepository : BaseRepository<tblGenerateSummon>, ItblGenerateSummonRepository
{
 public tblGenerateSummonRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
