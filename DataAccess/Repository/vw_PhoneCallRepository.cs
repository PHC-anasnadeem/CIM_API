using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_PhoneCallRepository : BaseRepository<vw_PhoneCall>, Ivw_PhoneCallRepository
{
 public vw_PhoneCallRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
