using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblComplaint_ConvictionTypeDetail_TransactionRepository : BaseRepository<tblComplaint_ConvictionTypeDetail_Transaction>, ItblComplaint_ConvictionTypeDetail_TransactionRepository
{
 public tblComplaint_ConvictionTypeDetail_TransactionRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
