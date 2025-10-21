using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblTitleRepository : BaseRepository<tblTitle>, ItblTitleRepository
{
 public tblTitleRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
