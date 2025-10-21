using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblHCE_TransactionRepository : BaseRepository<tblHCE_Transaction>, ItblHCE_TransactionRepository
{
 public tblHCE_TransactionRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
