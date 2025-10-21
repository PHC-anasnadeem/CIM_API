using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class QuackeryNature_WebRepository : BaseRepository<QuackeryNature_Web>, IQuackeryNature_WebRepository
{
 public QuackeryNature_WebRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
