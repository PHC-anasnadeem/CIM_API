using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class RG_Date_Update_31thDec2021Repository : BaseRepository<RG_Date_Update_31thDec2021>, IRG_Date_Update_31thDec2021Repository
{
 public RG_Date_Update_31thDec2021Repository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
