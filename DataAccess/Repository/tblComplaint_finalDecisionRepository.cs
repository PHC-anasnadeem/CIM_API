using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblComplaint_finalDecisionRepository : BaseRepository<tblComplaint_finalDecision>, ItblComplaint_finalDecisionRepository
{
 public tblComplaint_finalDecisionRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
