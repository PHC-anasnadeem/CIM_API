using System.Collections.Generic;
using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
using Microsoft.Data.SqlClient;
using System.Collections;
using Service.Contracts;
using System.Data;
using System.Linq.Expressions;
using System.Linq;
using System;
namespace Service.Services
{
public class PhcRegistration_EquipmentService : IPhcRegistration_EquipmentService
{
private readonly IPhcRegistration_EquipmentRepository _PhcRegistration_EquipmentRepository;
private readonly IUnitofWork _unitOfWork;
public PhcRegistration_EquipmentService(IPhcRegistration_EquipmentRepository objPhcRegistration_EquipmentRepository, IUnitofWork unitOfWork)
{
 _PhcRegistration_EquipmentRepository = objPhcRegistration_EquipmentRepository;
 _unitOfWork = unitOfWork;
}
#region IPhcRegistration_EquipmentService Members
public IEnumerable<PhcRegistration_Equipment> GetPhcRegistration_Equipments()
{
 return _PhcRegistration_EquipmentRepository.GetAll();
}
public IQueryable<PhcRegistration_Equipment> GetPhcRegistration_Equipments(Expression<Func<PhcRegistration_Equipment, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _PhcRegistration_EquipmentRepository.GetMany(where);
}
public PhcRegistration_Equipment GetPhcRegistration_EquipmentById(int id)
{
 return _PhcRegistration_EquipmentRepository.GetById(id);
}
public void InsertPhcRegistration_Equipment(PhcRegistration_Equipment objPhcRegistration_Equipment)
{
_PhcRegistration_EquipmentRepository.Add(objPhcRegistration_Equipment);
_unitOfWork.Commit();
}
public void InsertBulkPhcRegistration_Equipment(IEnumerable<PhcRegistration_Equipment> objPhcRegistration_Equipment)
{
foreach (var item in objPhcRegistration_Equipment)
{
 _PhcRegistration_EquipmentRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatePhcRegistration_Equipment(PhcRegistration_Equipment objPhcRegistration_Equipment)
{
   _PhcRegistration_EquipmentRepository.Update(objPhcRegistration_Equipment);
   _unitOfWork.Commit();
 }
public void DeletePhcRegistration_Equipment(PhcRegistration_Equipment objPhcRegistration_Equipment)
{
    _PhcRegistration_EquipmentRepository.Delete(objPhcRegistration_Equipment);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _PhcRegistration_EquipmentRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _PhcRegistration_EquipmentRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_PhcRegistration_EquipmentRepository != null)
       {
           _PhcRegistration_EquipmentRepository.Dispose();
       }
       if (_unitOfWork != null)
       {
           _unitOfWork.Dispose();
       }
   }
 }
 public void Dispose()
 {
     Dispose(true);
    GC.SuppressFinalize(this);
}
 ~PhcRegistration_EquipmentService()
 {
     Dispose();
 }
}
}
