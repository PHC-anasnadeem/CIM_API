using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblHospital_Charges_Covid19Repository : BaseRepository<tblHospital_Charges_Covid19>, ItblHospital_Charges_Covid19Repository
{
 public tblHospital_Charges_Covid19Repository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
