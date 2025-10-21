using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblHCERegistration_TransactionRepository : BaseRepository<tblHCERegistration_Transaction>, ItblHCERegistration_TransactionRepository
{
 public tblHCERegistration_TransactionRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
