using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblHcsp_Training_TransactionRepository : BaseRepository<tblHcsp_Training_Transaction>, ItblHcsp_Training_TransactionRepository
{
 public tblHcsp_Training_TransactionRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
