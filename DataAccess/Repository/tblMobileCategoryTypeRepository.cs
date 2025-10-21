using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblMobileCategoryTypeRepository : BaseRepository<tblMobileCategoryType>, ItblMobileCategoryTypeRepository
{
 public tblMobileCategoryTypeRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
