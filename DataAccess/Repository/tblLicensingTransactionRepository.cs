using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblLicensingTransactionRepository : BaseRepository<tblLicensingTransaction>, ItblLicensingTransactionRepository
{
 public tblLicensingTransactionRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
