using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class Reg_Date_Update_3rdJan2022Repository : BaseRepository<Reg_Date_Update_3rdJan2022>, IReg_Date_Update_3rdJan2022Repository
{
 public Reg_Date_Update_3rdJan2022Repository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
