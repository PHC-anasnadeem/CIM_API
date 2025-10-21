using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblAQCDailyActivityReportRepository : BaseRepository<tblAQCDailyActivityReport>, ItblAQCDailyActivityReportRepository
{
 public tblAQCDailyActivityReportRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
