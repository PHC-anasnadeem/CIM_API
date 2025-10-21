using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblHcsp_TrainingMasterRepository : BaseRepository<tblHcsp_TrainingMaster>, ItblHcsp_TrainingMasterRepository
{
 public tblHcsp_TrainingMasterRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
