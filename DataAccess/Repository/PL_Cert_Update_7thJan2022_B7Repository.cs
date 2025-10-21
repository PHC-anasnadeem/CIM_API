using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class PL_Cert_Update_7thJan2022_B7Repository : BaseRepository<PL_Cert_Update_7thJan2022_B7>, IPL_Cert_Update_7thJan2022_B7Repository
{
 public PL_Cert_Update_7thJan2022_B7Repository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
