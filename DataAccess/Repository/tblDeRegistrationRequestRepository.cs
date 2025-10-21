using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblDeRegistrationRequestRepository : BaseRepository<tblDeRegistrationRequest>, ItblDeRegistrationRequestRepository
{
 public tblDeRegistrationRequestRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
