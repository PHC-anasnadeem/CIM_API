using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblCaseLitigationStage_TransactionRepository : BaseRepository<tblCaseLitigationStage_Transaction>, ItblCaseLitigationStage_TransactionRepository
{
 public tblCaseLitigationStage_TransactionRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
