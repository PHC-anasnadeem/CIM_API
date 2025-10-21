using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblQuackSealedRegister_TransactionRepository : BaseRepository<tblQuackSealedRegister_Transaction>, ItblQuackSealedRegister_TransactionRepository
{
 public tblQuackSealedRegister_TransactionRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
