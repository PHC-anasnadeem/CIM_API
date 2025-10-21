using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblLicensePyament_RegNumRepository : BaseRepository<tblLicensePyament_RegNum>, ItblLicensePyament_RegNumRepository
{
 public tblLicensePyament_RegNumRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
