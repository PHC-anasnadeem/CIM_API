using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblBOC_DesignationRepository : BaseRepository<tblBOC_Designation>, ItblBOC_DesignationRepository
{
 public tblBOC_DesignationRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
