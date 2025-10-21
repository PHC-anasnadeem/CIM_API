using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblAQCDisposalReportRepository : BaseRepository<tblAQCDisposalReport>, ItblAQCDisposalReportRepository
{
 public tblAQCDisposalReportRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
