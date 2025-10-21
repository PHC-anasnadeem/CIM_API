using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblRegistration_ServicesProvidedDetail_TransanctionRepository : BaseRepository<tblRegistration_ServicesProvidedDetail_Transanction>, ItblRegistration_ServicesProvidedDetail_TransanctionRepository
{
 public tblRegistration_ServicesProvidedDetail_TransanctionRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
