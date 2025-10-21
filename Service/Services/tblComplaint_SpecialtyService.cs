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
public class tblComplaint_SpecialtyService : ItblComplaint_SpecialtyService
{
private readonly ItblComplaint_SpecialtyRepository _tblComplaint_SpecialtyRepository;
private readonly IUnitofWork _unitOfWork;
public tblComplaint_SpecialtyService(ItblComplaint_SpecialtyRepository objtblComplaint_SpecialtyRepository, IUnitofWork unitOfWork)
{
 _tblComplaint_SpecialtyRepository = objtblComplaint_SpecialtyRepository;
 _unitOfWork = unitOfWork;
}
#region ItblComplaint_SpecialtyService Members
public IEnumerable<tblComplaint_Specialty> GettblComplaint_Specialtys()
{
 return _tblComplaint_SpecialtyRepository.GetAll();
}
public IQueryable<tblComplaint_Specialty> GettblComplaint_Specialtys(Expression<Func<tblComplaint_Specialty, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblComplaint_SpecialtyRepository.GetMany(where);
}
public tblComplaint_Specialty GettblComplaint_SpecialtyById(int id)
{
 return _tblComplaint_SpecialtyRepository.GetById(id);
}
public void InserttblComplaint_Specialty(tblComplaint_Specialty objtblComplaint_Specialty)
{
_tblComplaint_SpecialtyRepository.Add(objtblComplaint_Specialty);
_unitOfWork.Commit();
}
public void InsertBulktblComplaint_Specialty(IEnumerable<tblComplaint_Specialty> objtblComplaint_Specialty)
{
foreach (var item in objtblComplaint_Specialty)
{
 _tblComplaint_SpecialtyRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblComplaint_Specialty(tblComplaint_Specialty objtblComplaint_Specialty)
{
   _tblComplaint_SpecialtyRepository.Update(objtblComplaint_Specialty);
   _unitOfWork.Commit();
 }
public void DeletetblComplaint_Specialty(tblComplaint_Specialty objtblComplaint_Specialty)
{
    _tblComplaint_SpecialtyRepository.Delete(objtblComplaint_Specialty);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblComplaint_SpecialtyRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblComplaint_SpecialtyRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblComplaint_SpecialtyRepository != null)
       {
           _tblComplaint_SpecialtyRepository.Dispose();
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
 ~tblComplaint_SpecialtyService()
 {
     Dispose();
 }
}
}
