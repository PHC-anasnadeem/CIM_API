using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblDirectorateWiseCaseLitigationReportRepository : BaseRepository<tblDirectorateWiseCaseLitigationReport>, ItblDirectorateWiseCaseLitigationReportRepository
{
 public tblDirectorateWiseCaseLitigationReportRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
