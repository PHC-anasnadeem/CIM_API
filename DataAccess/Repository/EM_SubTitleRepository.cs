using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class EM_SubTitleRepository : BaseRepository<EM_SubTitle>, IEM_SubTitleRepository
{
 public EM_SubTitleRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
