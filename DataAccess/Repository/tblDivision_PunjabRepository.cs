using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblDivision_PunjabRepository : BaseRepository<tblDivision_Punjab>, ItblDivision_PunjabRepository
{
 public tblDivision_PunjabRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
