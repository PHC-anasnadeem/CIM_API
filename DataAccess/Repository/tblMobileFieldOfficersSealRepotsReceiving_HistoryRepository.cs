using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblMobileFieldOfficersSealRepotsReceiving_HistoryRepository : BaseRepository<tblMobileFieldOfficersSealRepotsReceiving_History>, ItblMobileFieldOfficersSealRepotsReceiving_HistoryRepository
{
 public tblMobileFieldOfficersSealRepotsReceiving_HistoryRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
