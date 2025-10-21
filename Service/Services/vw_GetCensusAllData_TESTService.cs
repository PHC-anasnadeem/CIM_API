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
public class vw_GetCensusAllData_TESTService : Ivw_GetCensusAllData_TESTService
{
private readonly Ivw_GetCensusAllData_TESTRepository _vw_GetCensusAllData_TESTRepository;
private readonly IUnitofWork _unitOfWork;
public vw_GetCensusAllData_TESTService(Ivw_GetCensusAllData_TESTRepository objvw_GetCensusAllData_TESTRepository, IUnitofWork unitOfWork)
{
 _vw_GetCensusAllData_TESTRepository = objvw_GetCensusAllData_TESTRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetCensusAllData_TESTService Members
public IEnumerable<vw_GetCensusAllData_TEST> Getvw_GetCensusAllData_TESTs()
{
 return _vw_GetCensusAllData_TESTRepository.GetAll();
}
public IQueryable<vw_GetCensusAllData_TEST> Getvw_GetCensusAllData_TESTs(Expression<Func<vw_GetCensusAllData_TEST, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetCensusAllData_TESTRepository.GetMany(where);
}
public vw_GetCensusAllData_TEST Getvw_GetCensusAllData_TESTById(int id)
{
 return _vw_GetCensusAllData_TESTRepository.GetById(id);
}
public void Insertvw_GetCensusAllData_TEST(vw_GetCensusAllData_TEST objvw_GetCensusAllData_TEST)
{
_vw_GetCensusAllData_TESTRepository.Add(objvw_GetCensusAllData_TEST);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetCensusAllData_TEST(IEnumerable<vw_GetCensusAllData_TEST> objvw_GetCensusAllData_TEST)
{
foreach (var item in objvw_GetCensusAllData_TEST)
{
 _vw_GetCensusAllData_TESTRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetCensusAllData_TEST(vw_GetCensusAllData_TEST objvw_GetCensusAllData_TEST)
{
   _vw_GetCensusAllData_TESTRepository.Update(objvw_GetCensusAllData_TEST);
   _unitOfWork.Commit();
 }
public void Deletevw_GetCensusAllData_TEST(vw_GetCensusAllData_TEST objvw_GetCensusAllData_TEST)
{
    _vw_GetCensusAllData_TESTRepository.Delete(objvw_GetCensusAllData_TEST);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetCensusAllData_TESTRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetCensusAllData_TESTRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetCensusAllData_TESTRepository != null)
       {
           _vw_GetCensusAllData_TESTRepository.Dispose();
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
 ~vw_GetCensusAllData_TESTService()
 {
     Dispose();
 }
}
}
