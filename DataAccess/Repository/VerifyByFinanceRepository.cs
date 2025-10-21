using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class VerifyByFinanceRepository : BaseRepository<VerifyByFinance>, IVerifyByFinanceRepository
{
 public VerifyByFinanceRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
