using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class TransactionLogRepository : BaseRepository<TransactionLog>, ITransactionLogRepository
{
 public TransactionLogRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
