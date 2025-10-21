using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblRegistration_ServicesProvidedDetailRepository : BaseRepository<tblRegistration_ServicesProvidedDetail>, ItblRegistration_ServicesProvidedDetailRepository
{
 public tblRegistration_ServicesProvidedDetailRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
