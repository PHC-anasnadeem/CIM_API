using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetFinalIDWithMultipleRegNoRepository : BaseRepository<vw_GetFinalIDWithMultipleRegNo>, Ivw_GetFinalIDWithMultipleRegNoRepository
{
 public vw_GetFinalIDWithMultipleRegNoRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
