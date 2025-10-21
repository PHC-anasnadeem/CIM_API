using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class LAP_Staff_Summery_DataRepository : BaseRepository<LAP_Staff_Summery_Data>, ILAP_Staff_Summery_DataRepository
{
 public LAP_Staff_Summery_DataRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
