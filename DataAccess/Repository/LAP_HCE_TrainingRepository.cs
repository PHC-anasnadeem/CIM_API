using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class LAP_HCE_TrainingRepository : BaseRepository<LAP_HCE_Training>, ILAP_HCE_TrainingRepository
{
 public LAP_HCE_TrainingRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
