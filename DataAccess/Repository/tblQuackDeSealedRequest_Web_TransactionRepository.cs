using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblQuackDeSealedRequest_Web_TransactionRepository : BaseRepository<tblQuackDeSealedRequest_Web_Transaction>, ItblQuackDeSealedRequest_Web_TransactionRepository
{
 public tblQuackDeSealedRequest_Web_TransactionRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
