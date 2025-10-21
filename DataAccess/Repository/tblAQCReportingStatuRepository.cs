using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblAQCReportingStatuRepository : BaseRepository<tblAQCReportingStatu>, ItblAQCReportingStatuRepository
{
 public tblAQCReportingStatuRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
