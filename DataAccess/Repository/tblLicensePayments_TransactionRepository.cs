using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblLicensePayments_TransactionRepository : BaseRepository<tblLicensePayments_Transaction>, ItblLicensePayments_TransactionRepository
{
 public tblLicensePayments_TransactionRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
