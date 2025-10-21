using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetAllAQCDataForCOODashBoardRepository : BaseRepository<vw_GetAllAQCDataForCOODashBoard>, Ivw_GetAllAQCDataForCOODashBoardRepository
{
 public vw_GetAllAQCDataForCOODashBoardRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
