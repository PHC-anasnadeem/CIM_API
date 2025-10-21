using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class HCEFileReceivedCount_TransactionRepository : BaseRepository<HCEFileReceivedCount_Transaction>, IHCEFileReceivedCount_TransactionRepository
{
 public HCEFileReceivedCount_TransactionRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
