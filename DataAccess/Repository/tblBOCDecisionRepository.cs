using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblBOCDecisionRepository : BaseRepository<tblBOCDecision>, ItblBOCDecisionRepository
{
 public tblBOCDecisionRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
