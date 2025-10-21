using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblBOCDecision_TransactionRepository : BaseRepository<tblBOCDecision_Transaction>, ItblBOCDecision_TransactionRepository
{
 public tblBOCDecision_TransactionRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
