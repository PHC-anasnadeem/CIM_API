using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblQuackSealed_Web_TransactionRepository : BaseRepository<tblQuackSealed_Web_Transaction>, ItblQuackSealed_Web_TransactionRepository
{
 public tblQuackSealed_Web_TransactionRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
