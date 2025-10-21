using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblTHQ_DHQNonMedicalEquipmentRepository : BaseRepository<tblTHQ_DHQNonMedicalEquipment>, ItblTHQ_DHQNonMedicalEquipmentRepository
{
 public tblTHQ_DHQNonMedicalEquipmentRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
