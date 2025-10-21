using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblHearingSchedulerRepository : BaseRepository<tblHearingScheduler>, ItblHearingSchedulerRepository
{
 public tblHearingSchedulerRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
