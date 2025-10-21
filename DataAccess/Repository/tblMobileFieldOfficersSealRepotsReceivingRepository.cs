using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblMobileFieldOfficersSealRepotsReceivingRepository : BaseRepository<tblMobileFieldOfficersSealRepotsReceiving>, ItblMobileFieldOfficersSealRepotsReceivingRepository
{
 public tblMobileFieldOfficersSealRepotsReceivingRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
