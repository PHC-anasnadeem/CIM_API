using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class EM_TitleRepository : BaseRepository<EM_Title>, IEM_TitleRepository
{
 public EM_TitleRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
