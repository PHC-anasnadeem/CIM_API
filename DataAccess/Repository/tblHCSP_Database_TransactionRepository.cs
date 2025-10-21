using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblHCSP_Database_TransactionRepository : BaseRepository<tblHCSP_Database_Transaction>, ItblHCSP_Database_TransactionRepository
{
 public tblHCSP_Database_TransactionRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
