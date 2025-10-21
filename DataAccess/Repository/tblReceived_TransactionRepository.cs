using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblReceived_TransactionRepository : BaseRepository<tblReceived_Transaction>, ItblReceived_TransactionRepository
{
 public tblReceived_TransactionRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
