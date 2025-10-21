using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_Print_PaymentChallan_LicensingRepository : BaseRepository<vw_Print_PaymentChallan_Licensing>, Ivw_Print_PaymentChallan_LicensingRepository
{
 public vw_Print_PaymentChallan_LicensingRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
