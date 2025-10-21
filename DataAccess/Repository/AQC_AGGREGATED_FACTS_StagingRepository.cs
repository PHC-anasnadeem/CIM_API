using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class AQC_AGGREGATED_FACTS_StagingRepository : BaseRepository<AQC_AGGREGATED_FACTS_Staging>, IAQC_AGGREGATED_FACTS_StagingRepository
{
 public AQC_AGGREGATED_FACTS_StagingRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
