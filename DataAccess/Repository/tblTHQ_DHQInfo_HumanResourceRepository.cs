using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblTHQ_DHQInfo_HumanResourceRepository : BaseRepository<tblTHQ_DHQInfo_HumanResource>, ItblTHQ_DHQInfo_HumanResourceRepository
{
 public tblTHQ_DHQInfo_HumanResourceRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
