using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblQuackeryNature_Web_TransactionRepository : BaseRepository<tblQuackeryNature_Web_Transaction>, ItblQuackeryNature_Web_TransactionRepository
{
 public tblQuackeryNature_Web_TransactionRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
