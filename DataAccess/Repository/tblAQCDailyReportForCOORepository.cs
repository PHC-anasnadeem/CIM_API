using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblAQCDailyReportForCOORepository : BaseRepository<tblAQCDailyReportForCOO>, ItblAQCDailyReportForCOORepository
{
 public tblAQCDailyReportForCOORepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
