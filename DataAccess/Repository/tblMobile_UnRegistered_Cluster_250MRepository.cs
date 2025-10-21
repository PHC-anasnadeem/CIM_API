using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblMobile_UnRegistered_Cluster_250MRepository : BaseRepository<tblMobile_UnRegistered_Cluster_250M>, ItblMobile_UnRegistered_Cluster_250MRepository
{
 public tblMobile_UnRegistered_Cluster_250MRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
