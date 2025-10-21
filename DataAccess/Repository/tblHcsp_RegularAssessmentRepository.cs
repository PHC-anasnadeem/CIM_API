using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblHcsp_RegularAssessmentRepository : BaseRepository<tblHcsp_RegularAssessment>, ItblHcsp_RegularAssessmentRepository
{
 public tblHcsp_RegularAssessmentRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
