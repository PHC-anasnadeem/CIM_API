using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblDespatched_TransactionRepository : BaseRepository<tblDespatched_Transaction>, ItblDespatched_TransactionRepository
{
 public tblDespatched_TransactionRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
