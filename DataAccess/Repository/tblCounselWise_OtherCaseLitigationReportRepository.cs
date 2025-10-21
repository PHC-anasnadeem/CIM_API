using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblCounselWise_OtherCaseLitigationReportRepository : BaseRepository<tblCounselWise_OtherCaseLitigationReport>, ItblCounselWise_OtherCaseLitigationReportRepository
{
 public tblCounselWise_OtherCaseLitigationReportRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
