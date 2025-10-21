using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblCensusCompleteData_TESTRepository : BaseRepository<tblCensusCompleteData_TEST>, ItblCensusCompleteData_TESTRepository
{
 public tblCensusCompleteData_TESTRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
