using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblHcsp_TrainingDetail_TransactionRepository : BaseRepository<tblHcsp_TrainingDetail_Transaction>, ItblHcsp_TrainingDetail_TransactionRepository
{
 public tblHcsp_TrainingDetail_TransactionRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
