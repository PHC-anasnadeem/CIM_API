using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblInstrument_TypeRepository : BaseRepository<tblInstrument_Type>, ItblInstrument_TypeRepository
{
 public tblInstrument_TypeRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
