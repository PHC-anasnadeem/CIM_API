using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblBHUInfo_StaffPositionRepository : BaseRepository<tblBHUInfo_StaffPosition>, ItblBHUInfo_StaffPositionRepository
{
 public tblBHUInfo_StaffPositionRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
