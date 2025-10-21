using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblMobileHCEBasicInformationUpdateRepository : BaseRepository<tblMobileHCEBasicInformationUpdate>, ItblMobileHCEBasicInformationUpdateRepository
{
 public tblMobileHCEBasicInformationUpdateRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
