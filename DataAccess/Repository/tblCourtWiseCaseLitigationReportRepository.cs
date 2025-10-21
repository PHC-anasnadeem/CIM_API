using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblCourtWiseCaseLitigationReportRepository : BaseRepository<tblCourtWiseCaseLitigationReport>, ItblCourtWiseCaseLitigationReportRepository
{
 public tblCourtWiseCaseLitigationReportRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
