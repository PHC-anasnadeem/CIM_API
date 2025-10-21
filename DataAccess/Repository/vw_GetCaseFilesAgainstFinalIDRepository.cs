using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetCaseFilesAgainstFinalIDRepository : BaseRepository<vw_GetCaseFilesAgainstFinalID>, Ivw_GetCaseFilesAgainstFinalIDRepository
{
 public vw_GetCaseFilesAgainstFinalIDRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
