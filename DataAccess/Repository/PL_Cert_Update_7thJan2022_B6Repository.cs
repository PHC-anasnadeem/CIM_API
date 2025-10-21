using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class PL_Cert_Update_7thJan2022_B6Repository : BaseRepository<PL_Cert_Update_7thJan2022_B6>, IPL_Cert_Update_7thJan2022_B6Repository
{
 public PL_Cert_Update_7thJan2022_B6Repository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
