using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblCaseLitigationStageRepository : BaseRepository<tblCaseLitigationStage>, ItblCaseLitigationStageRepository
{
 public tblCaseLitigationStageRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
