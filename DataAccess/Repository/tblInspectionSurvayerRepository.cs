using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblInspectionSurvayerRepository : BaseRepository<tblInspectionSurvayer>, ItblInspectionSurvayerRepository
{
 public tblInspectionSurvayerRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
