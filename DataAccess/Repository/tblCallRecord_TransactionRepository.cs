using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblCallRecord_TransactionRepository : BaseRepository<tblCallRecord_Transaction>, ItblCallRecord_TransactionRepository
{
 public tblCallRecord_TransactionRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
