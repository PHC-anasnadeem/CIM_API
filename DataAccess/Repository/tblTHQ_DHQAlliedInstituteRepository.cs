using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblTHQ_DHQAlliedInstituteRepository : BaseRepository<tblTHQ_DHQAlliedInstitute>, ItblTHQ_DHQAlliedInstituteRepository
{
 public tblTHQ_DHQAlliedInstituteRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
