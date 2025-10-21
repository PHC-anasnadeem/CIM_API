using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblTrainingCategoryRepository : BaseRepository<tblTrainingCategory>, ItblTrainingCategoryRepository
{
 public tblTrainingCategoryRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
