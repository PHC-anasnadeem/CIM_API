using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblHSPForReportRepository : BaseRepository<tblHSPForReport>, ItblHSPForReportRepository
{
 public tblHSPForReportRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
