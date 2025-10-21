using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblArtist_Detail_ImageRepository : BaseRepository<tblArtist_Detail_Image>, ItblArtist_Detail_ImageRepository
{
 public tblArtist_Detail_ImageRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
