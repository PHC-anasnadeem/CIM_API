using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class LAP_BedCapacity_Import_DataRepository : BaseRepository<LAP_BedCapacity_Import_Data>, ILAP_BedCapacity_Import_DataRepository
{
 public LAP_BedCapacity_Import_DataRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
