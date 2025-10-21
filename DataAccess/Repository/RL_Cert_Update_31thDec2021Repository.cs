using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class RL_Cert_Update_31thDec2021Repository : BaseRepository<RL_Cert_Update_31thDec2021>, IRL_Cert_Update_31thDec2021Repository
{
 public RL_Cert_Update_31thDec2021Repository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
