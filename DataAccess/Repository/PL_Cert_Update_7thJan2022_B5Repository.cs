using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class PL_Cert_Update_7thJan2022_B5Repository : BaseRepository<PL_Cert_Update_7thJan2022_B5>, IPL_Cert_Update_7thJan2022_B5Repository
{
 public PL_Cert_Update_7thJan2022_B5Repository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
