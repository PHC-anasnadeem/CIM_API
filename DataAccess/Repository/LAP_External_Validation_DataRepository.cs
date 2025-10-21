using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class LAP_External_Validation_DataRepository : BaseRepository<LAP_External_Validation_Data>, ILAP_External_Validation_DataRepository
{
 public LAP_External_Validation_DataRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
