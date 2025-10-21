using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblQuackSource_TransactionRepository : BaseRepository<tblQuackSource_Transaction>, ItblQuackSource_TransactionRepository
{
 public tblQuackSource_TransactionRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
