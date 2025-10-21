using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblUserOrganizationTypeRepository : BaseRepository<tblUserOrganizationType>, ItblUserOrganizationTypeRepository
{
 public tblUserOrganizationTypeRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
