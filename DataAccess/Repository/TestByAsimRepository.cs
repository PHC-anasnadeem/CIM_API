using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class TestByAsimRepository : BaseRepository<TestByAsim>, ITestByAsimRepository
{
 public TestByAsimRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
