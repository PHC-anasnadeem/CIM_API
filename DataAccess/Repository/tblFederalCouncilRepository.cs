using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblFederalCouncilRepository : BaseRepository<tblFederalCouncil>, ItblFederalCouncilRepository
{
 public tblFederalCouncilRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
