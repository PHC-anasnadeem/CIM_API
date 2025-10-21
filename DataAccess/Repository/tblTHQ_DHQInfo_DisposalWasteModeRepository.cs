using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblTHQ_DHQInfo_DisposalWasteModeRepository : BaseRepository<tblTHQ_DHQInfo_DisposalWasteMode>, ItblTHQ_DHQInfo_DisposalWasteModeRepository
{
 public tblTHQ_DHQInfo_DisposalWasteModeRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
