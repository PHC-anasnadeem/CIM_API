using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblBHUFacilityOutLookRepository : BaseRepository<tblBHUFacilityOutLook>, ItblBHUFacilityOutLookRepository
{
 public tblBHUFacilityOutLookRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
