using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_WeeklyHearingCountRepository : BaseRepository<vw_WeeklyHearingCount>, Ivw_WeeklyHearingCountRepository
{
 public vw_WeeklyHearingCountRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
