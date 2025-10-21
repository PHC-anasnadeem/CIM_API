using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblAQCMap_LOGRepository : BaseRepository<tblAQCMap_LOG>, ItblAQCMap_LOGRepository
{
 public tblAQCMap_LOGRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
