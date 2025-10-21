using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblComplaintStatusReportRepository : BaseRepository<tblComplaintStatusReport>, ItblComplaintStatusReportRepository
{
 public tblComplaintStatusReportRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
