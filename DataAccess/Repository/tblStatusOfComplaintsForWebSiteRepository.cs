using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblStatusOfComplaintsForWebSiteRepository : BaseRepository<tblStatusOfComplaintsForWebSite>, ItblStatusOfComplaintsForWebSiteRepository
{
 public tblStatusOfComplaintsForWebSiteRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
