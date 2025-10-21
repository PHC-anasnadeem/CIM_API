using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class PL_Cert_Update_7thJan2022_B1Repository : BaseRepository<PL_Cert_Update_7thJan2022_B1>, IPL_Cert_Update_7thJan2022_B1Repository
{
 public PL_Cert_Update_7thJan2022_B1Repository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
