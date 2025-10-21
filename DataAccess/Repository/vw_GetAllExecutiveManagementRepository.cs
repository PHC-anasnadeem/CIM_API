using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetAllExecutiveManagementRepository : BaseRepository<vw_GetAllExecutiveManagement>, Ivw_GetAllExecutiveManagementRepository
{
 public vw_GetAllExecutiveManagementRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
