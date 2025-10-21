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
public class vw_GetPHC_CensusCombineData_25jan2018Service : Ivw_GetPHC_CensusCombineData_25jan2018Service
{
private readonly Ivw_GetPHC_CensusCombineData_25jan2018Repository _vw_GetPHC_CensusCombineData_25jan2018Repository;
private readonly IUnitofWork _unitOfWork;
public vw_GetPHC_CensusCombineData_25jan2018Service(Ivw_GetPHC_CensusCombineData_25jan2018Repository objvw_GetPHC_CensusCombineData_25jan2018Repository, IUnitofWork unitOfWork)
{
 _vw_GetPHC_CensusCombineData_25jan2018Repository = objvw_GetPHC_CensusCombineData_25jan2018Repository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetPHC_CensusCombineData_25jan2018Service Members
public IEnumerable<vw_GetPHC_CensusCombineData_25jan2018> Getvw_GetPHC_CensusCombineData_25jan2018s()
{
 return _vw_GetPHC_CensusCombineData_25jan2018Repository.GetAll();
}
public IQueryable<vw_GetPHC_CensusCombineData_25jan2018> Getvw_GetPHC_CensusCombineData_25jan2018s(Expression<Func<vw_GetPHC_CensusCombineData_25jan2018, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetPHC_CensusCombineData_25jan2018Repository.GetMany(where);
}
public vw_GetPHC_CensusCombineData_25jan2018 Getvw_GetPHC_CensusCombineData_25jan2018ById(int id)
{
 return _vw_GetPHC_CensusCombineData_25jan2018Repository.GetById(id);
}
public void Insertvw_GetPHC_CensusCombineData_25jan2018(vw_GetPHC_CensusCombineData_25jan2018 objvw_GetPHC_CensusCombineData_25jan2018)
{
_vw_GetPHC_CensusCombineData_25jan2018Repository.Add(objvw_GetPHC_CensusCombineData_25jan2018);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetPHC_CensusCombineData_25jan2018(IEnumerable<vw_GetPHC_CensusCombineData_25jan2018> objvw_GetPHC_CensusCombineData_25jan2018)
{
foreach (var item in objvw_GetPHC_CensusCombineData_25jan2018)
{
 _vw_GetPHC_CensusCombineData_25jan2018Repository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetPHC_CensusCombineData_25jan2018(vw_GetPHC_CensusCombineData_25jan2018 objvw_GetPHC_CensusCombineData_25jan2018)
{
   _vw_GetPHC_CensusCombineData_25jan2018Repository.Update(objvw_GetPHC_CensusCombineData_25jan2018);
   _unitOfWork.Commit();
 }
public void Deletevw_GetPHC_CensusCombineData_25jan2018(vw_GetPHC_CensusCombineData_25jan2018 objvw_GetPHC_CensusCombineData_25jan2018)
{
    _vw_GetPHC_CensusCombineData_25jan2018Repository.Delete(objvw_GetPHC_CensusCombineData_25jan2018);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetPHC_CensusCombineData_25jan2018Repository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetPHC_CensusCombineData_25jan2018Repository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetPHC_CensusCombineData_25jan2018Repository != null)
       {
           _vw_GetPHC_CensusCombineData_25jan2018Repository.Dispose();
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
 ~vw_GetPHC_CensusCombineData_25jan2018Service()
 {
     Dispose();
 }
}
}
