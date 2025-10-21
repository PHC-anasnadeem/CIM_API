using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblPayment_Detail_TransactionRepository : BaseRepository<tblPayment_Detail_Transaction>, ItblPayment_Detail_TransactionRepository
{
 public tblPayment_Detail_TransactionRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
