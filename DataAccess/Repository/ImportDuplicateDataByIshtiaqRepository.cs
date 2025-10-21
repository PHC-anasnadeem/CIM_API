using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class ImportDuplicateDataByIshtiaqRepository : BaseRepository<ImportDuplicateDataByIshtiaq>, IImportDuplicateDataByIshtiaqRepository
{
 public ImportDuplicateDataByIshtiaqRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
