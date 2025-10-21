using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblTHQ_DHQInformationRepository : BaseRepository<tblTHQ_DHQInformation>, ItblTHQ_DHQInformationRepository
{
 public tblTHQ_DHQInformationRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
