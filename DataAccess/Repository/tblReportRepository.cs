using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblReportRepository : BaseRepository<tblReport>, ItblReportRepository
{
 public tblReportRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
