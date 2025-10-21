using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblTrainingMaster_backupRepository : BaseRepository<tblTrainingMaster_backup>, ItblTrainingMaster_backupRepository
{
 public tblTrainingMaster_backupRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
