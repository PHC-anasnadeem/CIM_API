using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblReportCategoryRepository : BaseRepository<tblReportCategory>, ItblReportCategoryRepository
{
 public tblReportCategoryRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
