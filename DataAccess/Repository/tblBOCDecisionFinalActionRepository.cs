using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblBOCDecisionFinalActionRepository : BaseRepository<tblBOCDecisionFinalAction>, ItblBOCDecisionFinalActionRepository
{
 public tblBOCDecisionFinalActionRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
