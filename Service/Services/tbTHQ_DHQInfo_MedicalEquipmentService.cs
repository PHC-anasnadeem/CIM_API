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
public class tbTHQ_DHQInfo_MedicalEquipmentService : ItbTHQ_DHQInfo_MedicalEquipmentService
{
private readonly ItbTHQ_DHQInfo_MedicalEquipmentRepository _tbTHQ_DHQInfo_MedicalEquipmentRepository;
private readonly IUnitofWork _unitOfWork;
public tbTHQ_DHQInfo_MedicalEquipmentService(ItbTHQ_DHQInfo_MedicalEquipmentRepository objtbTHQ_DHQInfo_MedicalEquipmentRepository, IUnitofWork unitOfWork)
{
 _tbTHQ_DHQInfo_MedicalEquipmentRepository = objtbTHQ_DHQInfo_MedicalEquipmentRepository;
 _unitOfWork = unitOfWork;
}
#region ItbTHQ_DHQInfo_MedicalEquipmentService Members
public IEnumerable<tbTHQ_DHQInfo_MedicalEquipment> GettbTHQ_DHQInfo_MedicalEquipments()
{
 return _tbTHQ_DHQInfo_MedicalEquipmentRepository.GetAll();
}
public IQueryable<tbTHQ_DHQInfo_MedicalEquipment> GettbTHQ_DHQInfo_MedicalEquipments(Expression<Func<tbTHQ_DHQInfo_MedicalEquipment, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tbTHQ_DHQInfo_MedicalEquipmentRepository.GetMany(where);
}
public tbTHQ_DHQInfo_MedicalEquipment GettbTHQ_DHQInfo_MedicalEquipmentById(int id)
{
 return _tbTHQ_DHQInfo_MedicalEquipmentRepository.GetById(id);
}
public void InserttbTHQ_DHQInfo_MedicalEquipment(tbTHQ_DHQInfo_MedicalEquipment objtbTHQ_DHQInfo_MedicalEquipment)
{
_tbTHQ_DHQInfo_MedicalEquipmentRepository.Add(objtbTHQ_DHQInfo_MedicalEquipment);
_unitOfWork.Commit();
}
public void InsertBulktbTHQ_DHQInfo_MedicalEquipment(IEnumerable<tbTHQ_DHQInfo_MedicalEquipment> objtbTHQ_DHQInfo_MedicalEquipment)
{
foreach (var item in objtbTHQ_DHQInfo_MedicalEquipment)
{
 _tbTHQ_DHQInfo_MedicalEquipmentRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetbTHQ_DHQInfo_MedicalEquipment(tbTHQ_DHQInfo_MedicalEquipment objtbTHQ_DHQInfo_MedicalEquipment)
{
   _tbTHQ_DHQInfo_MedicalEquipmentRepository.Update(objtbTHQ_DHQInfo_MedicalEquipment);
   _unitOfWork.Commit();
 }
public void DeletetbTHQ_DHQInfo_MedicalEquipment(tbTHQ_DHQInfo_MedicalEquipment objtbTHQ_DHQInfo_MedicalEquipment)
{
    _tbTHQ_DHQInfo_MedicalEquipmentRepository.Delete(objtbTHQ_DHQInfo_MedicalEquipment);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tbTHQ_DHQInfo_MedicalEquipmentRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tbTHQ_DHQInfo_MedicalEquipmentRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tbTHQ_DHQInfo_MedicalEquipmentRepository != null)
       {
           _tbTHQ_DHQInfo_MedicalEquipmentRepository.Dispose();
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
 ~tbTHQ_DHQInfo_MedicalEquipmentService()
 {
     Dispose();
 }
}
}
