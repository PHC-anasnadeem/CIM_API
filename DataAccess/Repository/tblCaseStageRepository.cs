using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblCaseStageRepository : BaseRepository<tblCaseStage>, ItblCaseStageRepository
{
 public tblCaseStageRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
