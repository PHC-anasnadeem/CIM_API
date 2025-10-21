using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class Sheet1_Repository : BaseRepository<Sheet1_>, ISheet1_Repository
{
 public Sheet1_Repository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
