using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblPhcRegistration_Machinery_TransactionRepository : BaseRepository<tblPhcRegistration_Machinery_Transaction>, ItblPhcRegistration_Machinery_TransactionRepository
{
 public tblPhcRegistration_Machinery_TransactionRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
