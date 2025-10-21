using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblHCE_PaymentHistoryRepository : BaseRepository<tblHCE_PaymentHistory>, ItblHCE_PaymentHistoryRepository
{
 public tblHCE_PaymentHistoryRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
