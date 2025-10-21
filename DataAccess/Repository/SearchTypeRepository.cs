using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class SearchTypeRepository : BaseRepository<SearchType>, ISearchTypeRepository
{
 public SearchTypeRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
