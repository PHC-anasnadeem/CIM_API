using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblTHQ_DHQInfo_FacilityOutLookRepository : BaseRepository<tblTHQ_DHQInfo_FacilityOutLook>, ItblTHQ_DHQInfo_FacilityOutLookRepository
{
 public tblTHQ_DHQInfo_FacilityOutLookRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
