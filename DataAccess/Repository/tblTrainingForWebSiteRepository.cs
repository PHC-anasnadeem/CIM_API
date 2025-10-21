using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblTrainingForWebSiteRepository : BaseRepository<tblTrainingForWebSite>, ItblTrainingForWebSiteRepository
{
 public tblTrainingForWebSiteRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
