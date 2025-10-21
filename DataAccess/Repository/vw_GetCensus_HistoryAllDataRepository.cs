using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetCensus_HistoryAllDataRepository : BaseRepository<vw_GetCensus_HistoryAllData>, Ivw_GetCensus_HistoryAllDataRepository
{
 public vw_GetCensus_HistoryAllDataRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
