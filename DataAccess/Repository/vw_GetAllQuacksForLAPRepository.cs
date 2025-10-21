using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetAllQuacksForLAPRepository : BaseRepository<vw_GetAllQuacksForLAP>, Ivw_GetAllQuacksForLAPRepository
{
 public vw_GetAllQuacksForLAPRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
