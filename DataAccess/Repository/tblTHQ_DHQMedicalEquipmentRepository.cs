using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblTHQ_DHQMedicalEquipmentRepository : BaseRepository<tblTHQ_DHQMedicalEquipment>, ItblTHQ_DHQMedicalEquipmentRepository
{
 public tblTHQ_DHQMedicalEquipmentRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
