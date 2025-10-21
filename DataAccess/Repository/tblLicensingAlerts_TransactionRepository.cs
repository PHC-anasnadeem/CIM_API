using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblLicensingAlerts_TransactionRepository : BaseRepository<tblLicensingAlerts_Transaction>, ItblLicensingAlerts_TransactionRepository
{
 public tblLicensingAlerts_TransactionRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
