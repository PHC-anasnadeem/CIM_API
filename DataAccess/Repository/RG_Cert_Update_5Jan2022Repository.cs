using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class RG_Cert_Update_5Jan2022Repository : BaseRepository<RG_Cert_Update_5Jan2022>, IRG_Cert_Update_5Jan2022Repository
{
 public RG_Cert_Update_5Jan2022Repository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
