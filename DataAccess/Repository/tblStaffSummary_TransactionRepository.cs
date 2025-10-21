using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblStaffSummary_TransactionRepository : BaseRepository<tblStaffSummary_Transaction>, ItblStaffSummary_TransactionRepository
{
 public tblStaffSummary_TransactionRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
