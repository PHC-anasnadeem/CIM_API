using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblBHUStaffPositionRepository : BaseRepository<tblBHUStaffPosition>, ItblBHUStaffPositionRepository
{
 public tblBHUStaffPositionRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
