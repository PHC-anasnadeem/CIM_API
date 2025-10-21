using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetAllCaseLitigationDetailRepository : BaseRepository<vw_GetAllCaseLitigationDetail>, Ivw_GetAllCaseLitigationDetailRepository
{
 public vw_GetAllCaseLitigationDetailRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
