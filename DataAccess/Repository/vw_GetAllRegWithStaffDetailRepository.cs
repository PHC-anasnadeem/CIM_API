using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetAllRegWithStaffDetailRepository : BaseRepository<vw_GetAllRegWithStaffDetail>, Ivw_GetAllRegWithStaffDetailRepository
{
 public vw_GetAllRegWithStaffDetailRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
