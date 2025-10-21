using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblFacilitatorDataRepository : BaseRepository<tblFacilitatorData>, ItblFacilitatorDataRepository
{
 public tblFacilitatorDataRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
