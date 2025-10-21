using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class LAP_BuildingPlan_Import_DataRepository : BaseRepository<LAP_BuildingPlan_Import_Data>, ILAP_BuildingPlan_Import_DataRepository
{
 public LAP_BuildingPlan_Import_DataRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
