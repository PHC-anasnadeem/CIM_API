using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblLegal_Travel_TransactionRepository : BaseRepository<tblLegal_Travel_Transaction>, ItblLegal_Travel_TransactionRepository
{
 public tblLegal_Travel_TransactionRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
