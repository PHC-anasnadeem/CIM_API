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
public class tblTHQ_DHQNonMedicalEquipmentService : ItblTHQ_DHQNonMedicalEquipmentService
{
private readonly ItblTHQ_DHQNonMedicalEquipmentRepository _tblTHQ_DHQNonMedicalEquipmentRepository;
private readonly IUnitofWork _unitOfWork;
public tblTHQ_DHQNonMedicalEquipmentService(ItblTHQ_DHQNonMedicalEquipmentRepository objtblTHQ_DHQNonMedicalEquipmentRepository, IUnitofWork unitOfWork)
{
 _tblTHQ_DHQNonMedicalEquipmentRepository = objtblTHQ_DHQNonMedicalEquipmentRepository;
 _unitOfWork = unitOfWork;
}
#region ItblTHQ_DHQNonMedicalEquipmentService Members
public IEnumerable<tblTHQ_DHQNonMedicalEquipment> GettblTHQ_DHQNonMedicalEquipments()
{
 return _tblTHQ_DHQNonMedicalEquipmentRepository.GetAll();
}
public IQueryable<tblTHQ_DHQNonMedicalEquipment> GettblTHQ_DHQNonMedicalEquipments(Expression<Func<tblTHQ_DHQNonMedicalEquipment, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblTHQ_DHQNonMedicalEquipmentRepository.GetMany(where);
}
public tblTHQ_DHQNonMedicalEquipment GettblTHQ_DHQNonMedicalEquipmentById(int id)
{
 return _tblTHQ_DHQNonMedicalEquipmentRepository.GetById(id);
}
public void InserttblTHQ_DHQNonMedicalEquipment(tblTHQ_DHQNonMedicalEquipment objtblTHQ_DHQNonMedicalEquipment)
{
_tblTHQ_DHQNonMedicalEquipmentRepository.Add(objtblTHQ_DHQNonMedicalEquipment);
_unitOfWork.Commit();
}
public void InsertBulktblTHQ_DHQNonMedicalEquipment(IEnumerable<tblTHQ_DHQNonMedicalEquipment> objtblTHQ_DHQNonMedicalEquipment)
{
foreach (var item in objtblTHQ_DHQNonMedicalEquipment)
{
 _tblTHQ_DHQNonMedicalEquipmentRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblTHQ_DHQNonMedicalEquipment(tblTHQ_DHQNonMedicalEquipment objtblTHQ_DHQNonMedicalEquipment)
{
   _tblTHQ_DHQNonMedicalEquipmentRepository.Update(objtblTHQ_DHQNonMedicalEquipment);
   _unitOfWork.Commit();
 }
public void DeletetblTHQ_DHQNonMedicalEquipment(tblTHQ_DHQNonMedicalEquipment objtblTHQ_DHQNonMedicalEquipment)
{
    _tblTHQ_DHQNonMedicalEquipmentRepository.Delete(objtblTHQ_DHQNonMedicalEquipment);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblTHQ_DHQNonMedicalEquipmentRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblTHQ_DHQNonMedicalEquipmentRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblTHQ_DHQNonMedicalEquipmentRepository != null)
       {
           _tblTHQ_DHQNonMedicalEquipmentRepository.Dispose();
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
 ~tblTHQ_DHQNonMedicalEquipmentService()
 {
     Dispose();
 }
}
}
