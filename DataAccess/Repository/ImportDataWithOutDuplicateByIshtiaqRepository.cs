using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class ImportDataWithOutDuplicateByIshtiaqRepository : BaseRepository<ImportDataWithOutDuplicateByIshtiaq>, IImportDataWithOutDuplicateByIshtiaqRepository
{
 public ImportDataWithOutDuplicateByIshtiaqRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
