using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblRegistration_ServicesProvidedRepository : BaseRepository<tblRegistration_ServicesProvided>, ItblRegistration_ServicesProvidedRepository
{
 public tblRegistration_ServicesProvidedRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
