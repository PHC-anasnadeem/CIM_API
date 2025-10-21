using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblFileUploadRepository : BaseRepository<tblFileUpload>, ItblFileUploadRepository
{
 public tblFileUploadRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
