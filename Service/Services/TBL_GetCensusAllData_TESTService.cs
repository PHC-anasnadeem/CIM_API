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
public class TBL_GetCensusAllData_TESTService : ITBL_GetCensusAllData_TESTService
{
private readonly ITBL_GetCensusAllData_TESTRepository _TBL_GetCensusAllData_TESTRepository;
private readonly IUnitofWork _unitOfWork;
public TBL_GetCensusAllData_TESTService(ITBL_GetCensusAllData_TESTRepository objTBL_GetCensusAllData_TESTRepository, IUnitofWork unitOfWork)
{
 _TBL_GetCensusAllData_TESTRepository = objTBL_GetCensusAllData_TESTRepository;
 _unitOfWork = unitOfWork;
}
#region ITBL_GetCensusAllData_TESTService Members
public IEnumerable<TBL_GetCensusAllData_TEST> GetTBL_GetCensusAllData_TESTs()
{
 return _TBL_GetCensusAllData_TESTRepository.GetAll();
}
public IQueryable<TBL_GetCensusAllData_TEST> GetTBL_GetCensusAllData_TESTs(Expression<Func<TBL_GetCensusAllData_TEST, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _TBL_GetCensusAllData_TESTRepository.GetMany(where);
}
public TBL_GetCensusAllData_TEST GetTBL_GetCensusAllData_TESTById(int id)
{
 return _TBL_GetCensusAllData_TESTRepository.GetById(id);
}
public void InsertTBL_GetCensusAllData_TEST(TBL_GetCensusAllData_TEST objTBL_GetCensusAllData_TEST)
{
_TBL_GetCensusAllData_TESTRepository.Add(objTBL_GetCensusAllData_TEST);
_unitOfWork.Commit();
}
public void InsertBulkTBL_GetCensusAllData_TEST(IEnumerable<TBL_GetCensusAllData_TEST> objTBL_GetCensusAllData_TEST)
{
foreach (var item in objTBL_GetCensusAllData_TEST)
{
 _TBL_GetCensusAllData_TESTRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateTBL_GetCensusAllData_TEST(TBL_GetCensusAllData_TEST objTBL_GetCensusAllData_TEST)
{
   _TBL_GetCensusAllData_TESTRepository.Update(objTBL_GetCensusAllData_TEST);
   _unitOfWork.Commit();
 }
public void DeleteTBL_GetCensusAllData_TEST(TBL_GetCensusAllData_TEST objTBL_GetCensusAllData_TEST)
{
    _TBL_GetCensusAllData_TESTRepository.Delete(objTBL_GetCensusAllData_TEST);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _TBL_GetCensusAllData_TESTRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _TBL_GetCensusAllData_TESTRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_TBL_GetCensusAllData_TESTRepository != null)
       {
           _TBL_GetCensusAllData_TESTRepository.Dispose();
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
 ~TBL_GetCensusAllData_TESTService()
 {
     Dispose();
 }
}
}
