using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblCaseLitigation_TransactionRepository : BaseRepository<tblCaseLitigation_Transaction>, ItblCaseLitigation_TransactionRepository
{
 public tblCaseLitigation_TransactionRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
