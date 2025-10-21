using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblQuackRegister_TransactionRepository : BaseRepository<tblQuackRegister_Transaction>, ItblQuackRegister_TransactionRepository
{
 public tblQuackRegister_TransactionRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
