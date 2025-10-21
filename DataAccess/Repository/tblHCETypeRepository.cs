using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblHCETypeRepository : BaseRepository<tblHCEType>, ItblHCETypeRepository
{
 public tblHCETypeRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
