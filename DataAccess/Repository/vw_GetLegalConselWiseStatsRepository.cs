using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetLegalConselWiseStatsRepository : BaseRepository<vw_GetLegalConselWiseStats>, Ivw_GetLegalConselWiseStatsRepository
{
 public vw_GetLegalConselWiseStatsRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
