using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblMonitoringTransactionRepository : BaseRepository<tblMonitoringTransaction>, ItblMonitoringTransactionRepository
{
 public tblMonitoringTransactionRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
