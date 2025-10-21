using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetAllDocumentArchiveRepository : BaseRepository<vw_GetAllDocumentArchive>, Ivw_GetAllDocumentArchiveRepository
{
 public vw_GetAllDocumentArchiveRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
