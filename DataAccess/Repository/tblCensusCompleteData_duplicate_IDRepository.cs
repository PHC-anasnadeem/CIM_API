using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblCensusCompleteData_duplicate_IDRepository : BaseRepository<tblCensusCompleteData_duplicate_ID>, ItblCensusCompleteData_duplicate_IDRepository
{
 public tblCensusCompleteData_duplicate_IDRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
