using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class LAP_Services_Import_DataRepository : BaseRepository<LAP_Services_Import_Data>, ILAP_Services_Import_DataRepository
{
 public LAP_Services_Import_DataRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
