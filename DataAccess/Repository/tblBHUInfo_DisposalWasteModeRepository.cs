using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblBHUInfo_DisposalWasteModeRepository : BaseRepository<tblBHUInfo_DisposalWasteMode>, ItblBHUInfo_DisposalWasteModeRepository
{
 public tblBHUInfo_DisposalWasteModeRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
