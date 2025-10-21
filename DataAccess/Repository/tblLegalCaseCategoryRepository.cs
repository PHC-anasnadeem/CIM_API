using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblLegalCaseCategoryRepository : BaseRepository<tblLegalCaseCategory>, ItblLegalCaseCategoryRepository
{
 public tblLegalCaseCategoryRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
