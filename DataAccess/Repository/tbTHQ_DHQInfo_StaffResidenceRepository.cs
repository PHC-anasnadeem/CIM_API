using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tbTHQ_DHQInfo_StaffResidenceRepository : BaseRepository<tbTHQ_DHQInfo_StaffResidence>, ItbTHQ_DHQInfo_StaffResidenceRepository
{
 public tbTHQ_DHQInfo_StaffResidenceRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
