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
public class tblMobileUser_District_TESTService : ItblMobileUser_District_TESTService
{
private readonly ItblMobileUser_District_TESTRepository _tblMobileUser_District_TESTRepository;
private readonly IUnitofWork _unitOfWork;
public tblMobileUser_District_TESTService(ItblMobileUser_District_TESTRepository objtblMobileUser_District_TESTRepository, IUnitofWork unitOfWork)
{
 _tblMobileUser_District_TESTRepository = objtblMobileUser_District_TESTRepository;
 _unitOfWork = unitOfWork;
}
#region ItblMobileUser_District_TESTService Members
public IEnumerable<tblMobileUser_District_TEST> GettblMobileUser_District_TESTs()
{
 return _tblMobileUser_District_TESTRepository.GetAll();
}
public IQueryable<tblMobileUser_District_TEST> GettblMobileUser_District_TESTs(Expression<Func<tblMobileUser_District_TEST, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblMobileUser_District_TESTRepository.GetMany(where);
}
public tblMobileUser_District_TEST GettblMobileUser_District_TESTById(int id)
{
 return _tblMobileUser_District_TESTRepository.GetById(id);
}
public void InserttblMobileUser_District_TEST(tblMobileUser_District_TEST objtblMobileUser_District_TEST)
{
_tblMobileUser_District_TESTRepository.Add(objtblMobileUser_District_TEST);
_unitOfWork.Commit();
}
public void InsertBulktblMobileUser_District_TEST(IEnumerable<tblMobileUser_District_TEST> objtblMobileUser_District_TEST)
{
foreach (var item in objtblMobileUser_District_TEST)
{
 _tblMobileUser_District_TESTRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblMobileUser_District_TEST(tblMobileUser_District_TEST objtblMobileUser_District_TEST)
{
   _tblMobileUser_District_TESTRepository.Update(objtblMobileUser_District_TEST);
   _unitOfWork.Commit();
 }
public void DeletetblMobileUser_District_TEST(tblMobileUser_District_TEST objtblMobileUser_District_TEST)
{
    _tblMobileUser_District_TESTRepository.Delete(objtblMobileUser_District_TEST);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblMobileUser_District_TESTRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblMobileUser_District_TESTRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblMobileUser_District_TESTRepository != null)
       {
           _tblMobileUser_District_TESTRepository.Dispose();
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
 ~tblMobileUser_District_TESTService()
 {
     Dispose();
 }
}
}
