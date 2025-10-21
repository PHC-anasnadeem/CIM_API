using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class PL_Cert_Update_7thJan2022_B4Repository : BaseRepository<PL_Cert_Update_7thJan2022_B4>, IPL_Cert_Update_7thJan2022_B4Repository
{
 public PL_Cert_Update_7thJan2022_B4Repository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
