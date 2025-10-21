using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetAllCaseLitigationRepository : BaseRepository<vw_GetAllCaseLitigation>, Ivw_GetAllCaseLitigationRepository
{
 public vw_GetAllCaseLitigationRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
