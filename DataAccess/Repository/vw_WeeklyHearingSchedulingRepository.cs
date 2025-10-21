using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_WeeklyHearingSchedulingRepository : BaseRepository<vw_WeeklyHearingScheduling>, Ivw_WeeklyHearingSchedulingRepository
{
 public vw_WeeklyHearingSchedulingRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
