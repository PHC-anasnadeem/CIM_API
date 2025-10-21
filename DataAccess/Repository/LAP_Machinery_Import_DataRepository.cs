using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class LAP_Machinery_Import_DataRepository : BaseRepository<LAP_Machinery_Import_Data>, ILAP_Machinery_Import_DataRepository
{
 public LAP_Machinery_Import_DataRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
