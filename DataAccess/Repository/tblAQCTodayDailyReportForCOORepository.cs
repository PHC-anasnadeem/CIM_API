using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblAQCTodayDailyReportForCOORepository : BaseRepository<tblAQCTodayDailyReportForCOO>, ItblAQCTodayDailyReportForCOORepository
{
 public tblAQCTodayDailyReportForCOORepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
