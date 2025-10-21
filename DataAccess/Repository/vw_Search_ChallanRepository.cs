using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_Search_ChallanRepository : BaseRepository<vw_Search_Challan>, Ivw_Search_ChallanRepository
{
 public vw_Search_ChallanRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
