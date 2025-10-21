using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class AQC_AGGREGATED_FACTS_TempRepository : BaseRepository<AQC_AGGREGATED_FACTS_Temp>, IAQC_AGGREGATED_FACTS_TempRepository
{
 public AQC_AGGREGATED_FACTS_TempRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
