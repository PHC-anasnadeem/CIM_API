using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_Print_PaymentChallanRepository : BaseRepository<vw_Print_PaymentChallan>, Ivw_Print_PaymentChallanRepository
{
 public vw_Print_PaymentChallanRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
