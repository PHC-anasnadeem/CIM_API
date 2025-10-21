using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblMobileHCELocationInformationRepository : BaseRepository<tblMobileHCELocationInformation>, ItblMobileHCELocationInformationRepository
{
 public tblMobileHCELocationInformationRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
