using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class PL_Cert_Update_7thJan2022_B9Repository : BaseRepository<PL_Cert_Update_7thJan2022_B9>, IPL_Cert_Update_7thJan2022_B9Repository
{
 public PL_Cert_Update_7thJan2022_B9Repository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
