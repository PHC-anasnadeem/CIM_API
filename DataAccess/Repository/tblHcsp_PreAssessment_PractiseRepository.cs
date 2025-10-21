using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblHcsp_PreAssessment_PractiseRepository : BaseRepository<tblHcsp_PreAssessment_Practise>, ItblHcsp_PreAssessment_PractiseRepository
{
 public tblHcsp_PreAssessment_PractiseRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
