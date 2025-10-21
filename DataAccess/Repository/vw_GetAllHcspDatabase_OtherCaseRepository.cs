using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetAllHcspDatabase_OtherCaseRepository : BaseRepository<vw_GetAllHcspDatabase_OtherCase>, Ivw_GetAllHcspDatabase_OtherCaseRepository
{
 public vw_GetAllHcspDatabase_OtherCaseRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
