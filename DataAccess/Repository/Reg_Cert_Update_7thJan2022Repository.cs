using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class Reg_Cert_Update_7thJan2022Repository : BaseRepository<Reg_Cert_Update_7thJan2022>, IReg_Cert_Update_7thJan2022Repository
{
 public Reg_Cert_Update_7thJan2022Repository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
