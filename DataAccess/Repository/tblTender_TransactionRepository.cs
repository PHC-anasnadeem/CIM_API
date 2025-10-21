using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblTender_TransactionRepository : BaseRepository<tblTender_Transaction>, ItblTender_TransactionRepository
{
 public tblTender_TransactionRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
