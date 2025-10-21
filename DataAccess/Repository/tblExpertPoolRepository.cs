using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblExpertPoolRepository : BaseRepository<tblExpertPool>, ItblExpertPoolRepository
{
 public tblExpertPoolRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
