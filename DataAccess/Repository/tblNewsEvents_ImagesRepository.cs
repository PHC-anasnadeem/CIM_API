using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblNewsEvents_ImagesRepository : BaseRepository<tblNewsEvents_Images>, ItblNewsEvents_ImagesRepository
{
 public tblNewsEvents_ImagesRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
