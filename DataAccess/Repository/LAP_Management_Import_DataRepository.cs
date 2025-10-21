using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class LAP_Management_Import_DataRepository : BaseRepository<LAP_Management_Import_Data>, ILAP_Management_Import_DataRepository
{
 public LAP_Management_Import_DataRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
