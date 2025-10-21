using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblAQCBulkUpload_LOGRepository : BaseRepository<tblAQCBulkUpload_LOG>, ItblAQCBulkUpload_LOGRepository
{
 public tblAQCBulkUpload_LOGRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
