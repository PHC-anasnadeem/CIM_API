using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblHCSP_FieldWorker_TransactionRepository : BaseRepository<tblHCSP_FieldWorker_Transaction>, ItblHCSP_FieldWorker_TransactionRepository
{
 public tblHCSP_FieldWorker_TransactionRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
