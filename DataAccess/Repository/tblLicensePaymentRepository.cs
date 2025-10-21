using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblLicensePaymentRepository : BaseRepository<tblLicensePayment>, ItblLicensePaymentRepository
{
 public tblLicensePaymentRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
