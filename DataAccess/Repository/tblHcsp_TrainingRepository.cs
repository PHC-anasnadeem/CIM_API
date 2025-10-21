using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblHcsp_TrainingRepository : BaseRepository<tblHcsp_Training>, ItblHcsp_TrainingRepository
{
 public tblHcsp_TrainingRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
