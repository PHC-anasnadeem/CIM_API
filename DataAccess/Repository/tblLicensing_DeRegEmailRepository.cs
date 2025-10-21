using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblLicensing_DeRegEmailRepository : BaseRepository<tblLicensing_DeRegEmail>, ItblLicensing_DeRegEmailRepository
{
 public tblLicensing_DeRegEmailRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
