using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetAllComplaints_BocDecisionRepository : BaseRepository<vw_GetAllComplaints_BocDecision>, Ivw_GetAllComplaints_BocDecisionRepository
{
 public vw_GetAllComplaints_BocDecisionRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
