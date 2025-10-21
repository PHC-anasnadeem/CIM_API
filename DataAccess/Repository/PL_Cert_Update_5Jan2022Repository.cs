using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class PL_Cert_Update_5Jan2022Repository : BaseRepository<PL_Cert_Update_5Jan2022>, IPL_Cert_Update_5Jan2022Repository
{
 public PL_Cert_Update_5Jan2022Repository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
