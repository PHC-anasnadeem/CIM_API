using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblBOCDecisionFinalAction_TransactionRepository : BaseRepository<tblBOCDecisionFinalAction_Transaction>, ItblBOCDecisionFinalAction_TransactionRepository
{
 public tblBOCDecisionFinalAction_TransactionRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
