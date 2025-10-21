using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblHCEComplaintTransactionRepository : BaseRepository<tblHCEComplaintTransaction>, ItblHCEComplaintTransactionRepository
{
 public tblHCEComplaintTransactionRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
