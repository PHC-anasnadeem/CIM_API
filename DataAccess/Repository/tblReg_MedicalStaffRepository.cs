using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblReg_MedicalStaffRepository : BaseRepository<tblReg_MedicalStaff>, ItblReg_MedicalStaffRepository
{
 public tblReg_MedicalStaffRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
