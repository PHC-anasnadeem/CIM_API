using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class LAP_HCSP_Import_DataRepository : BaseRepository<LAP_HCSP_Import_Data>, ILAP_HCSP_Import_DataRepository
{
 public LAP_HCSP_Import_DataRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
