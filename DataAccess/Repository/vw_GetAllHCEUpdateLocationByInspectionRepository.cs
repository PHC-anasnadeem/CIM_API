using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetAllHCEUpdateLocationByInspectionRepository : BaseRepository<vw_GetAllHCEUpdateLocationByInspection>, Ivw_GetAllHCEUpdateLocationByInspectionRepository
{
 public vw_GetAllHCEUpdateLocationByInspectionRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
