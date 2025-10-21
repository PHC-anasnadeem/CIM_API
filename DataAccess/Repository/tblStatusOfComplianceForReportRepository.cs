using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblStatusOfComplianceForReportRepository : BaseRepository<tblStatusOfComplianceForReport>, ItblStatusOfComplianceForReportRepository
{
 public tblStatusOfComplianceForReportRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
