using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblQuackDeSealedRequest_WebRepository : BaseRepository<tblQuackDeSealedRequest_Web>, ItblQuackDeSealedRequest_WebRepository
{
 public tblQuackDeSealedRequest_WebRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
