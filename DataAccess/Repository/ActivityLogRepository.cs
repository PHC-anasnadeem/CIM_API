using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class ActivityLogRepository : BaseRepository<ActivityLog>, IActivityLogRepository
{
 public ActivityLogRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
