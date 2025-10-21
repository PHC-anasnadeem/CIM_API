using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblTHQ_DHQHumanResourceRepository : BaseRepository<tblTHQ_DHQHumanResource>, ItblTHQ_DHQHumanResourceRepository
{
 public tblTHQ_DHQHumanResourceRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
