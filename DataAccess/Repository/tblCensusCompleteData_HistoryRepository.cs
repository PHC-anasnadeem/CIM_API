using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblCensusCompleteData_HistoryRepository : BaseRepository<tblCensusCompleteData_History>, ItblCensusCompleteData_HistoryRepository
{
 public tblCensusCompleteData_HistoryRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
