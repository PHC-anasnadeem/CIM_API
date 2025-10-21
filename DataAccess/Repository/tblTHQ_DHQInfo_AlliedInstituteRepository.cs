using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblTHQ_DHQInfo_AlliedInstituteRepository : BaseRepository<tblTHQ_DHQInfo_AlliedInstitute>, ItblTHQ_DHQInfo_AlliedInstituteRepository
{
 public tblTHQ_DHQInfo_AlliedInstituteRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
