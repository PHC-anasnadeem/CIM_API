using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetExecutiveManagement_RegionalRepository : BaseRepository<vw_GetExecutiveManagement_Regional>, Ivw_GetExecutiveManagement_RegionalRepository
{
 public vw_GetExecutiveManagement_RegionalRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
