using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblBHUInformationRepository : BaseRepository<tblBHUInformation>, ItblBHUInformationRepository
{
 public tblBHUInformationRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
