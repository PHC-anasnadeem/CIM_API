using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class sqlmapoutputRepository : BaseRepository<sqlmapoutput>, IsqlmapoutputRepository
{
 public sqlmapoutputRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
