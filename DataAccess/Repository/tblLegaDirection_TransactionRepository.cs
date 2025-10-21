using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblLegaDirection_TransactionRepository : BaseRepository<tblLegaDirection_Transaction>, ItblLegaDirection_TransactionRepository
{
 public tblLegaDirection_TransactionRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
