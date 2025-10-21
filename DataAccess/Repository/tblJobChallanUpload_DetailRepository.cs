using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblJobChallanUpload_DetailRepository : BaseRepository<tblJobChallanUpload_Detail>, ItblJobChallanUpload_DetailRepository
{
 public tblJobChallanUpload_DetailRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
