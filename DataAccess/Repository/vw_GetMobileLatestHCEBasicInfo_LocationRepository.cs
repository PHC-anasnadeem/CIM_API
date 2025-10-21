using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetMobileLatestHCEBasicInfo_LocationRepository : BaseRepository<vw_GetMobileLatestHCEBasicInfo_Location>, Ivw_GetMobileLatestHCEBasicInfo_LocationRepository
{
 public vw_GetMobileLatestHCEBasicInfo_LocationRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
