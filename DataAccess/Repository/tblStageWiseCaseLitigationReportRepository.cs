using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblStageWiseCaseLitigationReportRepository : BaseRepository<tblStageWiseCaseLitigationReport>, ItblStageWiseCaseLitigationReportRepository
{
 public tblStageWiseCaseLitigationReportRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
