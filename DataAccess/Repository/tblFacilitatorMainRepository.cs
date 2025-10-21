using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblFacilitatorMainRepository : BaseRepository<tblFacilitatorMain>, ItblFacilitatorMainRepository
{
 public tblFacilitatorMainRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
