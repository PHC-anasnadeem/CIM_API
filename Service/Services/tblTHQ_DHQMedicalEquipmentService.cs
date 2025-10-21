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
public class tblTHQ_DHQMedicalEquipmentService : ItblTHQ_DHQMedicalEquipmentService
{
private readonly ItblTHQ_DHQMedicalEquipmentRepository _tblTHQ_DHQMedicalEquipmentRepository;
private readonly IUnitofWork _unitOfWork;
public tblTHQ_DHQMedicalEquipmentService(ItblTHQ_DHQMedicalEquipmentRepository objtblTHQ_DHQMedicalEquipmentRepository, IUnitofWork unitOfWork)
{
 _tblTHQ_DHQMedicalEquipmentRepository = objtblTHQ_DHQMedicalEquipmentRepository;
 _unitOfWork = unitOfWork;
}
#region ItblTHQ_DHQMedicalEquipmentService Members
public IEnumerable<tblTHQ_DHQMedicalEquipment> GettblTHQ_DHQMedicalEquipments()
{
 return _tblTHQ_DHQMedicalEquipmentRepository.GetAll();
}
public IQueryable<tblTHQ_DHQMedicalEquipment> GettblTHQ_DHQMedicalEquipments(Expression<Func<tblTHQ_DHQMedicalEquipment, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblTHQ_DHQMedicalEquipmentRepository.GetMany(where);
}
public tblTHQ_DHQMedicalEquipment GettblTHQ_DHQMedicalEquipmentById(int id)
{
 return _tblTHQ_DHQMedicalEquipmentRepository.GetById(id);
}
public void InserttblTHQ_DHQMedicalEquipment(tblTHQ_DHQMedicalEquipment objtblTHQ_DHQMedicalEquipment)
{
_tblTHQ_DHQMedicalEquipmentRepository.Add(objtblTHQ_DHQMedicalEquipment);
_unitOfWork.Commit();
}
public void InsertBulktblTHQ_DHQMedicalEquipment(IEnumerable<tblTHQ_DHQMedicalEquipment> objtblTHQ_DHQMedicalEquipment)
{
foreach (var item in objtblTHQ_DHQMedicalEquipment)
{
 _tblTHQ_DHQMedicalEquipmentRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblTHQ_DHQMedicalEquipment(tblTHQ_DHQMedicalEquipment objtblTHQ_DHQMedicalEquipment)
{
   _tblTHQ_DHQMedicalEquipmentRepository.Update(objtblTHQ_DHQMedicalEquipment);
   _unitOfWork.Commit();
 }
public void DeletetblTHQ_DHQMedicalEquipment(tblTHQ_DHQMedicalEquipment objtblTHQ_DHQMedicalEquipment)
{
    _tblTHQ_DHQMedicalEquipmentRepository.Delete(objtblTHQ_DHQMedicalEquipment);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblTHQ_DHQMedicalEquipmentRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblTHQ_DHQMedicalEquipmentRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblTHQ_DHQMedicalEquipmentRepository != null)
       {
           _tblTHQ_DHQMedicalEquipmentRepository.Dispose();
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
 ~tblTHQ_DHQMedicalEquipmentService()
 {
     Dispose();
 }
}
}
