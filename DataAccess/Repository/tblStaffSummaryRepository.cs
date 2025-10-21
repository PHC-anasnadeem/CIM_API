using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblStaffSummaryRepository : BaseRepository<tblStaffSummary>, ItblStaffSummaryRepository
{
 public tblStaffSummaryRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
