using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblHCSP_RRCertIssuedDetailRepository : BaseRepository<tblHCSP_RRCertIssuedDetail>, ItblHCSP_RRCertIssuedDetailRepository
{
 public tblHCSP_RRCertIssuedDetailRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
