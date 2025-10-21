using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblLegal_Payments_TransactionRepository : BaseRepository<tblLegal_Payments_Transaction>, ItblLegal_Payments_TransactionRepository
{
 public tblLegal_Payments_TransactionRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
