using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblBHUStaffResidenceStatuRepository : BaseRepository<tblBHUStaffResidenceStatu>, ItblBHUStaffResidenceStatuRepository
{
 public tblBHUStaffResidenceStatuRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
