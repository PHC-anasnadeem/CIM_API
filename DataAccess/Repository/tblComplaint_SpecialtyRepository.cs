using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblComplaint_SpecialtyRepository : BaseRepository<tblComplaint_Specialty>, ItblComplaint_SpecialtyRepository
{
 public tblComplaint_SpecialtyRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
