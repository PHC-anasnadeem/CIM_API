using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class LAP_Staff_Import_DataRepository : BaseRepository<LAP_Staff_Import_Data>, ILAP_Staff_Import_DataRepository
{
 public LAP_Staff_Import_DataRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
