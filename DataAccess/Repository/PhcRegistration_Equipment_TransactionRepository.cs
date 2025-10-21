using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class PhcRegistration_Equipment_TransactionRepository : BaseRepository<PhcRegistration_Equipment_Transaction>, IPhcRegistration_Equipment_TransactionRepository
{
 public PhcRegistration_Equipment_TransactionRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
