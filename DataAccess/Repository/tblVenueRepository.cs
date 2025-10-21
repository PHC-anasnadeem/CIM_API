using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblVenueRepository : BaseRepository<tblVenue>, ItblVenueRepository
{
 public tblVenueRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
