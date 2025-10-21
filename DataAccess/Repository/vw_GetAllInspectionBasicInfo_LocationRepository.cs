using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetAllInspectionBasicInfo_LocationRepository : BaseRepository<vw_GetAllInspectionBasicInfo_Location>, Ivw_GetAllInspectionBasicInfo_LocationRepository
{
 public vw_GetAllInspectionBasicInfo_LocationRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
