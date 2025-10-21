using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblRegistration_ServicesProvided_TransanctionRepository : BaseRepository<tblRegistration_ServicesProvided_Transanction>, ItblRegistration_ServicesProvided_TransanctionRepository
{
 public tblRegistration_ServicesProvided_TransanctionRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
