using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_Print_PaymentChallan_oldRepository : BaseRepository<vw_Print_PaymentChallan_old>, Ivw_Print_PaymentChallan_oldRepository
{
 public vw_Print_PaymentChallan_oldRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
