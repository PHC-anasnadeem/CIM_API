using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class AQC_AGGREGATED_FACTSRepository : BaseRepository<AQC_AGGREGATED_FACTS>, IAQC_AGGREGATED_FACTSRepository
{
 public AQC_AGGREGATED_FACTSRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
