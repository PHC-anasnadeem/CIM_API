using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblCounselWiseCaseLitigationReportRepository : BaseRepository<tblCounselWiseCaseLitigationReport>, ItblCounselWiseCaseLitigationReportRepository
{
 public tblCounselWiseCaseLitigationReportRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
