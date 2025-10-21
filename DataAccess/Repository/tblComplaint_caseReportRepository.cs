using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblComplaint_caseReportRepository : BaseRepository<tblComplaint_caseReport>, ItblComplaint_caseReportRepository
{
 public tblComplaint_caseReportRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
