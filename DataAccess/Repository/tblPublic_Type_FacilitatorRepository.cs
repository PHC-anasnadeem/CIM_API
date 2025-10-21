using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblPublic_Type_FacilitatorRepository : BaseRepository<tblPublic_Type_Facilitator>, ItblPublic_Type_FacilitatorRepository
{
 public tblPublic_Type_FacilitatorRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
