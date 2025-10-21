using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblBOCCommunicationPartyRepository : BaseRepository<tblBOCCommunicationParty>, ItblBOCCommunicationPartyRepository
{
 public tblBOCCommunicationPartyRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
