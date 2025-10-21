using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblFileEnteredStatus_TransactionRepository : BaseRepository<tblFileEnteredStatus_Transaction>, ItblFileEnteredStatus_TransactionRepository
{
 public tblFileEnteredStatus_TransactionRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
