using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblBHUInfo_FacilityOutLookRepository : BaseRepository<tblBHUInfo_FacilityOutLook>, ItblBHUInfo_FacilityOutLookRepository
{
 public tblBHUInfo_FacilityOutLookRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
