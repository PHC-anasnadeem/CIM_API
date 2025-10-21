using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblHCEMappedWithCensus_HistoryRepository : BaseRepository<tblHCEMappedWithCensus_History>, ItblHCEMappedWithCensus_HistoryRepository
{
 public tblHCEMappedWithCensus_HistoryRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
