using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblBOCCouncilorRepository : BaseRepository<tblBOCCouncilor>, ItblBOCCouncilorRepository
{
 public tblBOCCouncilorRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
