using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblCategoryWiseTrainingCountRepository : BaseRepository<tblCategoryWiseTrainingCount>, ItblCategoryWiseTrainingCountRepository
{
 public tblCategoryWiseTrainingCountRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
