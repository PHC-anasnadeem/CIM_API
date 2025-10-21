using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblHcsp_TrainingMaster_TransactionRepository : BaseRepository<tblHcsp_TrainingMaster_Transaction>, ItblHcsp_TrainingMaster_TransactionRepository
{
 public tblHcsp_TrainingMaster_TransactionRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
