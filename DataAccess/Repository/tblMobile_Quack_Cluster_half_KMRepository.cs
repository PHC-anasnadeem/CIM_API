using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblMobile_Quack_Cluster_half_KMRepository : BaseRepository<tblMobile_Quack_Cluster_half_KM>, ItblMobile_Quack_Cluster_half_KMRepository
{
 public tblMobile_Quack_Cluster_half_KMRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
