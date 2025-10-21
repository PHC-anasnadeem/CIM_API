using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetAllComplaintsForWebSiteRepository : BaseRepository<vw_GetAllComplaintsForWebSite>, Ivw_GetAllComplaintsForWebSiteRepository
{
 public vw_GetAllComplaintsForWebSiteRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
