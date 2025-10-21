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
public class tblReg_MedicalEquipmentService : ItblReg_MedicalEquipmentService
{
private readonly ItblReg_MedicalEquipmentRepository _tblReg_MedicalEquipmentRepository;
private readonly IUnitofWork _unitOfWork;
public tblReg_MedicalEquipmentService(ItblReg_MedicalEquipmentRepository objtblReg_MedicalEquipmentRepository, IUnitofWork unitOfWork)
{
 _tblReg_MedicalEquipmentRepository = objtblReg_MedicalEquipmentRepository;
 _unitOfWork = unitOfWork;
}
#region ItblReg_MedicalEquipmentService Members
public IEnumerable<tblReg_MedicalEquipment> GettblReg_MedicalEquipments()
{
 return _tblReg_MedicalEquipmentRepository.GetAll();
}
public IQueryable<tblReg_MedicalEquipment> GettblReg_MedicalEquipments(Expression<Func<tblReg_MedicalEquipment, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblReg_MedicalEquipmentRepository.GetMany(where);
}
public tblReg_MedicalEquipment GettblReg_MedicalEquipmentById(int id)
{
 return _tblReg_MedicalEquipmentRepository.GetById(id);
}
public void InserttblReg_MedicalEquipment(tblReg_MedicalEquipment objtblReg_MedicalEquipment)
{
_tblReg_MedicalEquipmentRepository.Add(objtblReg_MedicalEquipment);
_unitOfWork.Commit();
}
public void InsertBulktblReg_MedicalEquipment(IEnumerable<tblReg_MedicalEquipment> objtblReg_MedicalEquipment)
{
foreach (var item in objtblReg_MedicalEquipment)
{
 _tblReg_MedicalEquipmentRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblReg_MedicalEquipment(tblReg_MedicalEquipment objtblReg_MedicalEquipment)
{
   _tblReg_MedicalEquipmentRepository.Update(objtblReg_MedicalEquipment);
   _unitOfWork.Commit();
 }
public void DeletetblReg_MedicalEquipment(tblReg_MedicalEquipment objtblReg_MedicalEquipment)
{
    _tblReg_MedicalEquipmentRepository.Delete(objtblReg_MedicalEquipment);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblReg_MedicalEquipmentRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblReg_MedicalEquipmentRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblReg_MedicalEquipmentRepository != null)
       {
           _tblReg_MedicalEquipmentRepository.Dispose();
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
 ~tblReg_MedicalEquipmentService()
 {
     Dispose();
 }
}
}
