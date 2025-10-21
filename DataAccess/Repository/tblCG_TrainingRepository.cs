using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblCG_TrainingRepository : BaseRepository<tblCG_Training>, ItblCG_TrainingRepository
{
 public tblCG_TrainingRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
