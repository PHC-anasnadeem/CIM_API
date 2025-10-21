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
public class tblReg_MedicalStaffService : ItblReg_MedicalStaffService
{
private readonly ItblReg_MedicalStaffRepository _tblReg_MedicalStaffRepository;
private readonly IUnitofWork _unitOfWork;
public tblReg_MedicalStaffService(ItblReg_MedicalStaffRepository objtblReg_MedicalStaffRepository, IUnitofWork unitOfWork)
{
 _tblReg_MedicalStaffRepository = objtblReg_MedicalStaffRepository;
 _unitOfWork = unitOfWork;
}
#region ItblReg_MedicalStaffService Members
public IEnumerable<tblReg_MedicalStaff> GettblReg_MedicalStaffs()
{
 return _tblReg_MedicalStaffRepository.GetAll();
}
public IQueryable<tblReg_MedicalStaff> GettblReg_MedicalStaffs(Expression<Func<tblReg_MedicalStaff, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblReg_MedicalStaffRepository.GetMany(where);
}
public tblReg_MedicalStaff GettblReg_MedicalStaffById(int id)
{
 return _tblReg_MedicalStaffRepository.GetById(id);
}
public void InserttblReg_MedicalStaff(tblReg_MedicalStaff objtblReg_MedicalStaff)
{
_tblReg_MedicalStaffRepository.Add(objtblReg_MedicalStaff);
_unitOfWork.Commit();
}
public void InsertBulktblReg_MedicalStaff(IEnumerable<tblReg_MedicalStaff> objtblReg_MedicalStaff)
{
foreach (var item in objtblReg_MedicalStaff)
{
 _tblReg_MedicalStaffRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblReg_MedicalStaff(tblReg_MedicalStaff objtblReg_MedicalStaff)
{
   _tblReg_MedicalStaffRepository.Update(objtblReg_MedicalStaff);
   _unitOfWork.Commit();
 }
public void DeletetblReg_MedicalStaff(tblReg_MedicalStaff objtblReg_MedicalStaff)
{
    _tblReg_MedicalStaffRepository.Delete(objtblReg_MedicalStaff);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblReg_MedicalStaffRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblReg_MedicalStaffRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblReg_MedicalStaffRepository != null)
       {
           _tblReg_MedicalStaffRepository.Dispose();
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
 ~tblReg_MedicalStaffService()
 {
     Dispose();
 }
}
}
