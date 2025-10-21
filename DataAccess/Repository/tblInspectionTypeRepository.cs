using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblInspectionTypeRepository : BaseRepository<tblInspectionType>, ItblInspectionTypeRepository
{
 public tblInspectionTypeRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
