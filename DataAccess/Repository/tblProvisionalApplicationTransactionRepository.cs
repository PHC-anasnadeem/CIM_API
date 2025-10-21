using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblProvisionalApplicationTransactionRepository : BaseRepository<tblProvisionalApplicationTransaction>, ItblProvisionalApplicationTransactionRepository
{
 public tblProvisionalApplicationTransactionRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
