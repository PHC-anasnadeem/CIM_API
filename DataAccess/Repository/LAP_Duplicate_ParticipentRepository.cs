using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class LAP_Duplicate_ParticipentRepository : BaseRepository<LAP_Duplicate_Participent>, ILAP_Duplicate_ParticipentRepository
{
 public LAP_Duplicate_ParticipentRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
