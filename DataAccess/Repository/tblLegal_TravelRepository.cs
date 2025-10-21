using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblLegal_TravelRepository : BaseRepository<tblLegal_Travel>, ItblLegal_TravelRepository
{
 public tblLegal_TravelRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
