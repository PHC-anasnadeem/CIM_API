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
public class tblCensusCompleteData_TESTService : ItblCensusCompleteData_TESTService
{
private readonly ItblCensusCompleteData_TESTRepository _tblCensusCompleteData_TESTRepository;
private readonly IUnitofWork _unitOfWork;
public tblCensusCompleteData_TESTService(ItblCensusCompleteData_TESTRepository objtblCensusCompleteData_TESTRepository, IUnitofWork unitOfWork)
{
 _tblCensusCompleteData_TESTRepository = objtblCensusCompleteData_TESTRepository;
 _unitOfWork = unitOfWork;
}
#region ItblCensusCompleteData_TESTService Members
public IEnumerable<tblCensusCompleteData_TEST> GettblCensusCompleteData_TESTs()
{
 return _tblCensusCompleteData_TESTRepository.GetAll();
}
public IQueryable<tblCensusCompleteData_TEST> GettblCensusCompleteData_TESTs(Expression<Func<tblCensusCompleteData_TEST, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblCensusCompleteData_TESTRepository.GetMany(where);
}
public tblCensusCompleteData_TEST GettblCensusCompleteData_TESTById(int id)
{
 return _tblCensusCompleteData_TESTRepository.GetById(id);
}
public void InserttblCensusCompleteData_TEST(tblCensusCompleteData_TEST objtblCensusCompleteData_TEST)
{
_tblCensusCompleteData_TESTRepository.Add(objtblCensusCompleteData_TEST);
_unitOfWork.Commit();
}
public void InsertBulktblCensusCompleteData_TEST(IEnumerable<tblCensusCompleteData_TEST> objtblCensusCompleteData_TEST)
{
foreach (var item in objtblCensusCompleteData_TEST)
{
 _tblCensusCompleteData_TESTRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblCensusCompleteData_TEST(tblCensusCompleteData_TEST objtblCensusCompleteData_TEST)
{
   _tblCensusCompleteData_TESTRepository.Update(objtblCensusCompleteData_TEST);
   _unitOfWork.Commit();
 }
public void DeletetblCensusCompleteData_TEST(tblCensusCompleteData_TEST objtblCensusCompleteData_TEST)
{
    _tblCensusCompleteData_TESTRepository.Delete(objtblCensusCompleteData_TEST);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblCensusCompleteData_TESTRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblCensusCompleteData_TESTRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblCensusCompleteData_TESTRepository != null)
       {
           _tblCensusCompleteData_TESTRepository.Dispose();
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
 ~tblCensusCompleteData_TESTService()
 {
     Dispose();
 }
}
}
