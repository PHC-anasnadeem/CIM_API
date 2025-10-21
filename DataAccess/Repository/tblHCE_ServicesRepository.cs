using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblHCE_ServicesRepository : BaseRepository<tblHCE_Services>, ItblHCE_ServicesRepository
{
 public tblHCE_ServicesRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
