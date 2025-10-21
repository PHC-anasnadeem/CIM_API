using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblMobileImageFTPRepository : BaseRepository<tblMobileImageFTP>, ItblMobileImageFTPRepository
{
 public tblMobileImageFTPRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
