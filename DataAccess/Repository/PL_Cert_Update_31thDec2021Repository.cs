using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class PL_Cert_Update_31thDec2021Repository : BaseRepository<PL_Cert_Update_31thDec2021>, IPL_Cert_Update_31thDec2021Repository
{
 public PL_Cert_Update_31thDec2021Repository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
