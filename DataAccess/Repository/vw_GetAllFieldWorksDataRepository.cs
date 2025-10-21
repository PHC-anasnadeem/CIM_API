using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetAllFieldWorksDataRepository : BaseRepository<vw_GetAllFieldWorksData>, Ivw_GetAllFieldWorksDataRepository
{
 public vw_GetAllFieldWorksDataRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
