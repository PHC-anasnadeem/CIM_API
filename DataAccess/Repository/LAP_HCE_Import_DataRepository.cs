using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class LAP_HCE_Import_DataRepository : BaseRepository<LAP_HCE_Import_Data>, ILAP_HCE_Import_DataRepository
{
 public LAP_HCE_Import_DataRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
