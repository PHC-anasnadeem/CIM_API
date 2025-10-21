using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblWebSiteMarqueeRepository : BaseRepository<tblWebSiteMarquee>, ItblWebSiteMarqueeRepository
{
 public tblWebSiteMarqueeRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
