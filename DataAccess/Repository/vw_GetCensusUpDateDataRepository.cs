using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetCensusUpDateDataRepository : BaseRepository<vw_GetCensusUpDateData>, Ivw_GetCensusUpDateDataRepository
{
 public vw_GetCensusUpDateDataRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
