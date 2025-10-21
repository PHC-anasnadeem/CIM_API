using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblLicenseFee_TransactionRepository : BaseRepository<tblLicenseFee_Transaction>, ItblLicenseFee_TransactionRepository
{
 public tblLicenseFee_TransactionRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
