using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblCensusCompleteDataRepository : BaseRepository<tblCensusCompleteData>, ItblCensusCompleteDataRepository
{
 public tblCensusCompleteDataRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
