using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class LIST2Load_Repository : BaseRepository<LIST2Load_>, ILIST2Load_Repository
{
 public LIST2Load_Repository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
