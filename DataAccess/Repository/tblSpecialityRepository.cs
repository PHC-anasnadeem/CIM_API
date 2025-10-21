using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblSpecialityRepository : BaseRepository<tblSpeciality>, ItblSpecialityRepository
{
 public tblSpecialityRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
