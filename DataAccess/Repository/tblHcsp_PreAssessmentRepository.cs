using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblHcsp_PreAssessmentRepository : BaseRepository<tblHcsp_PreAssessment>, ItblHcsp_PreAssessmentRepository
{
 public tblHcsp_PreAssessmentRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
