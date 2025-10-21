using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class PL_Cert_Update_7thJan2022_B3Repository : BaseRepository<PL_Cert_Update_7thJan2022_B3>, IPL_Cert_Update_7thJan2022_B3Repository
{
 public PL_Cert_Update_7thJan2022_B3Repository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
