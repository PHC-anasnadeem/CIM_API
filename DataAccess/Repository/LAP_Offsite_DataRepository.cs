using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class LAP_Offsite_DataRepository : BaseRepository<LAP_Offsite_Data>, ILAP_Offsite_DataRepository
{
 public LAP_Offsite_DataRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
