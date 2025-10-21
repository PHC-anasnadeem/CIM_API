using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblComplaintSummaryRepository : BaseRepository<tblComplaintSummary>, ItblComplaintSummaryRepository
{
 public tblComplaintSummaryRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
