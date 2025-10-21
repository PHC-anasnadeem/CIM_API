using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class TEMP_2024_222Repository : BaseRepository<TEMP_2024_222>, ITEMP_2024_222Repository
{
 public TEMP_2024_222Repository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
