using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblArtist_DetailRepository : BaseRepository<tblArtist_Detail>, ItblArtist_DetailRepository
{
 public tblArtist_DetailRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
