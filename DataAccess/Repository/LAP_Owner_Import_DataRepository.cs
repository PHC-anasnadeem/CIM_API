using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class LAP_Owner_Import_DataRepository : BaseRepository<LAP_Owner_Import_Data>, ILAP_Owner_Import_DataRepository
{
 public LAP_Owner_Import_DataRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
