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
public class tbTHQ_DHQInfo_NonMedicalEquipmentService : ItbTHQ_DHQInfo_NonMedicalEquipmentService
{
private readonly ItbTHQ_DHQInfo_NonMedicalEquipmentRepository _tbTHQ_DHQInfo_NonMedicalEquipmentRepository;
private readonly IUnitofWork _unitOfWork;
public tbTHQ_DHQInfo_NonMedicalEquipmentService(ItbTHQ_DHQInfo_NonMedicalEquipmentRepository objtbTHQ_DHQInfo_NonMedicalEquipmentRepository, IUnitofWork unitOfWork)
{
 _tbTHQ_DHQInfo_NonMedicalEquipmentRepository = objtbTHQ_DHQInfo_NonMedicalEquipmentRepository;
 _unitOfWork = unitOfWork;
}
#region ItbTHQ_DHQInfo_NonMedicalEquipmentService Members
public IEnumerable<tbTHQ_DHQInfo_NonMedicalEquipment> GettbTHQ_DHQInfo_NonMedicalEquipments()
{
 return _tbTHQ_DHQInfo_NonMedicalEquipmentRepository.GetAll();
}
public IQueryable<tbTHQ_DHQInfo_NonMedicalEquipment> GettbTHQ_DHQInfo_NonMedicalEquipments(Expression<Func<tbTHQ_DHQInfo_NonMedicalEquipment, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tbTHQ_DHQInfo_NonMedicalEquipmentRepository.GetMany(where);
}
public tbTHQ_DHQInfo_NonMedicalEquipment GettbTHQ_DHQInfo_NonMedicalEquipmentById(int id)
{
 return _tbTHQ_DHQInfo_NonMedicalEquipmentRepository.GetById(id);
}
public void InserttbTHQ_DHQInfo_NonMedicalEquipment(tbTHQ_DHQInfo_NonMedicalEquipment objtbTHQ_DHQInfo_NonMedicalEquipment)
{
_tbTHQ_DHQInfo_NonMedicalEquipmentRepository.Add(objtbTHQ_DHQInfo_NonMedicalEquipment);
_unitOfWork.Commit();
}
public void InsertBulktbTHQ_DHQInfo_NonMedicalEquipment(IEnumerable<tbTHQ_DHQInfo_NonMedicalEquipment> objtbTHQ_DHQInfo_NonMedicalEquipment)
{
foreach (var item in objtbTHQ_DHQInfo_NonMedicalEquipment)
{
 _tbTHQ_DHQInfo_NonMedicalEquipmentRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetbTHQ_DHQInfo_NonMedicalEquipment(tbTHQ_DHQInfo_NonMedicalEquipment objtbTHQ_DHQInfo_NonMedicalEquipment)
{
   _tbTHQ_DHQInfo_NonMedicalEquipmentRepository.Update(objtbTHQ_DHQInfo_NonMedicalEquipment);
   _unitOfWork.Commit();
 }
public void DeletetbTHQ_DHQInfo_NonMedicalEquipment(tbTHQ_DHQInfo_NonMedicalEquipment objtbTHQ_DHQInfo_NonMedicalEquipment)
{
    _tbTHQ_DHQInfo_NonMedicalEquipmentRepository.Delete(objtbTHQ_DHQInfo_NonMedicalEquipment);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tbTHQ_DHQInfo_NonMedicalEquipmentRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tbTHQ_DHQInfo_NonMedicalEquipmentRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tbTHQ_DHQInfo_NonMedicalEquipmentRepository != null)
       {
           _tbTHQ_DHQInfo_NonMedicalEquipmentRepository.Dispose();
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
 ~tbTHQ_DHQInfo_NonMedicalEquipmentService()
 {
     Dispose();
 }
}
}
