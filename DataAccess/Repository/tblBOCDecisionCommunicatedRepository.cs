using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblBOCDecisionCommunicatedRepository : BaseRepository<tblBOCDecisionCommunicated>, ItblBOCDecisionCommunicatedRepository
{
 public tblBOCDecisionCommunicatedRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
