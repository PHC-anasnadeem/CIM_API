using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblHR_Degree_TitleRepository : BaseRepository<tblHR_Degree_Title>, ItblHR_Degree_TitleRepository
{
 public tblHR_Degree_TitleRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
