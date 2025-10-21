using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblAQCReportForCOORepository : BaseRepository<tblAQCReportForCOO>, ItblAQCReportForCOORepository
{
 public tblAQCReportForCOORepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
