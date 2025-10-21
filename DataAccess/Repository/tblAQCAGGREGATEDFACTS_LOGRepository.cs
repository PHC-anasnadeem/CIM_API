using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblAQCAGGREGATEDFACTS_LOGRepository : BaseRepository<tblAQCAGGREGATEDFACTS_LOG>, ItblAQCAGGREGATEDFACTS_LOGRepository
{
 public tblAQCAGGREGATEDFACTS_LOGRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
