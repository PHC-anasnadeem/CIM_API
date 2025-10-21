using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblBOCDecisionReminder_TransactionRepository : BaseRepository<tblBOCDecisionReminder_Transaction>, ItblBOCDecisionReminder_TransactionRepository
{
 public tblBOCDecisionReminder_TransactionRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
