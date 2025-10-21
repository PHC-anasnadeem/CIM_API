using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetLatestPhoneCallStatusRepository : BaseRepository<vw_GetLatestPhoneCallStatus>, Ivw_GetLatestPhoneCallStatusRepository
{
 public vw_GetLatestPhoneCallStatusRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
