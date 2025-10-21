using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblTHQ_DHQInfo_UtilityRepository : BaseRepository<tblTHQ_DHQInfo_Utility>, ItblTHQ_DHQInfo_UtilityRepository
{
 public tblTHQ_DHQInfo_UtilityRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
