using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class Census_DataWithNewUC_TownRepository : BaseRepository<Census_DataWithNewUC_Town>, ICensus_DataWithNewUC_TownRepository
{
 public Census_DataWithNewUC_TownRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
