using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class LAP_Equipment_Import_DataRepository : BaseRepository<LAP_Equipment_Import_Data>, ILAP_Equipment_Import_DataRepository
{
 public LAP_Equipment_Import_DataRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
