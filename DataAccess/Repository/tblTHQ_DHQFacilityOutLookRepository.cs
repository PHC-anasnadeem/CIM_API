using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblTHQ_DHQFacilityOutLookRepository : BaseRepository<tblTHQ_DHQFacilityOutLook>, ItblTHQ_DHQFacilityOutLookRepository
{
 public tblTHQ_DHQFacilityOutLookRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
