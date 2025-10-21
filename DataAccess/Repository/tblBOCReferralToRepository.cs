using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblBOCReferralToRepository : BaseRepository<tblBOCReferralTo>, ItblBOCReferralToRepository
{
 public tblBOCReferralToRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
