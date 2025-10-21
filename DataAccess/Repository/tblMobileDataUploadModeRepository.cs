using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblMobileDataUploadModeRepository : BaseRepository<tblMobileDataUploadMode>, ItblMobileDataUploadModeRepository
{
 public tblMobileDataUploadModeRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
