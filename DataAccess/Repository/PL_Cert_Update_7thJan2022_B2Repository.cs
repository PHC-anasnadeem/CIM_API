using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class PL_Cert_Update_7thJan2022_B2Repository : BaseRepository<PL_Cert_Update_7thJan2022_B2>, IPL_Cert_Update_7thJan2022_B2Repository
{
 public PL_Cert_Update_7thJan2022_B2Repository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
