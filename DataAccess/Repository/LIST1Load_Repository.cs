using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class LIST1Load_Repository : BaseRepository<LIST1Load_>, ILIST1Load_Repository
{
 public LIST1Load_Repository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
