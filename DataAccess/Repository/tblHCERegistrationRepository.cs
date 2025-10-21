using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblHCERegistrationRepository : BaseRepository<tblHCERegistration>, ItblHCERegistrationRepository
{
 public tblHCERegistrationRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
