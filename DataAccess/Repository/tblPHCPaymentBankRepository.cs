using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblPHCPaymentBankRepository : BaseRepository<tblPHCPaymentBank>, ItblPHCPaymentBankRepository
{
 public tblPHCPaymentBankRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
