using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblComplaintTransactionRepository : BaseRepository<tblComplaintTransaction>, ItblComplaintTransactionRepository
{
 public tblComplaintTransactionRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
