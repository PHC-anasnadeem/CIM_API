using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblCaseWorkerReportRepository : BaseRepository<tblCaseWorkerReport>, ItblCaseWorkerReportRepository
{
 public tblCaseWorkerReportRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
