using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetAllHcspDatabase_BKP_20FEB2023Repository : BaseRepository<vw_GetAllHcspDatabase_BKP_20FEB2023>, Ivw_GetAllHcspDatabase_BKP_20FEB2023Repository
{
 public vw_GetAllHcspDatabase_BKP_20FEB2023Repository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
