using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblComplaintAssessmentSummaryRepository : BaseRepository<tblComplaintAssessmentSummary>, ItblComplaintAssessmentSummaryRepository
{
 public tblComplaintAssessmentSummaryRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
