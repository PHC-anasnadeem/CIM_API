using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblComplaintScanDocRepository : BaseRepository<tblComplaintScanDoc>, ItblComplaintScanDocRepository
{
 public tblComplaintScanDocRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
