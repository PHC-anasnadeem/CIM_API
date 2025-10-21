using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblTHQ_DHQStaffResidenceRepository : BaseRepository<tblTHQ_DHQStaffResidence>, ItblTHQ_DHQStaffResidenceRepository
{
 public tblTHQ_DHQStaffResidenceRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
