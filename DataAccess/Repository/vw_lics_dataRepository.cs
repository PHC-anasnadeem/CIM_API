using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_lics_dataRepository : BaseRepository<vw_lics_data>, Ivw_lics_dataRepository
{
 public vw_lics_dataRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
