using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblBOCDecisionCommunicated_TransactionRepository : BaseRepository<tblBOCDecisionCommunicated_Transaction>, ItblBOCDecisionCommunicated_TransactionRepository
{
 public tblBOCDecisionCommunicated_TransactionRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
