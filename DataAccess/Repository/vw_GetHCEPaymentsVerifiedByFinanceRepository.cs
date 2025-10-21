using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetHCEPaymentsVerifiedByFinanceRepository : BaseRepository<vw_GetHCEPaymentsVerifiedByFinance>, Ivw_GetHCEPaymentsVerifiedByFinanceRepository
{
 public vw_GetHCEPaymentsVerifiedByFinanceRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
