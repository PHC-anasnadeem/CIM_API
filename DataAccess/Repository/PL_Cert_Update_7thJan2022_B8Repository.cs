using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class PL_Cert_Update_7thJan2022_B8Repository : BaseRepository<PL_Cert_Update_7thJan2022_B8>, IPL_Cert_Update_7thJan2022_B8Repository
{
 public PL_Cert_Update_7thJan2022_B8Repository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
