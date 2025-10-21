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
public class vw_GetCensusAllData_BKP_28June2022Service : Ivw_GetCensusAllData_BKP_28June2022Service
{
private readonly Ivw_GetCensusAllData_BKP_28June2022Repository _vw_GetCensusAllData_BKP_28June2022Repository;
private readonly IUnitofWork _unitOfWork;
public vw_GetCensusAllData_BKP_28June2022Service(Ivw_GetCensusAllData_BKP_28June2022Repository objvw_GetCensusAllData_BKP_28June2022Repository, IUnitofWork unitOfWork)
{
 _vw_GetCensusAllData_BKP_28June2022Repository = objvw_GetCensusAllData_BKP_28June2022Repository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetCensusAllData_BKP_28June2022Service Members
public IEnumerable<vw_GetCensusAllData_BKP_28June2022> Getvw_GetCensusAllData_BKP_28June2022s()
{
 return _vw_GetCensusAllData_BKP_28June2022Repository.GetAll();
}
public IQueryable<vw_GetCensusAllData_BKP_28June2022> Getvw_GetCensusAllData_BKP_28June2022s(Expression<Func<vw_GetCensusAllData_BKP_28June2022, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetCensusAllData_BKP_28June2022Repository.GetMany(where);
}
public vw_GetCensusAllData_BKP_28June2022 Getvw_GetCensusAllData_BKP_28June2022ById(int id)
{
 return _vw_GetCensusAllData_BKP_28June2022Repository.GetById(id);
}
public void Insertvw_GetCensusAllData_BKP_28June2022(vw_GetCensusAllData_BKP_28June2022 objvw_GetCensusAllData_BKP_28June2022)
{
_vw_GetCensusAllData_BKP_28June2022Repository.Add(objvw_GetCensusAllData_BKP_28June2022);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetCensusAllData_BKP_28June2022(IEnumerable<vw_GetCensusAllData_BKP_28June2022> objvw_GetCensusAllData_BKP_28June2022)
{
foreach (var item in objvw_GetCensusAllData_BKP_28June2022)
{
 _vw_GetCensusAllData_BKP_28June2022Repository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetCensusAllData_BKP_28June2022(vw_GetCensusAllData_BKP_28June2022 objvw_GetCensusAllData_BKP_28June2022)
{
   _vw_GetCensusAllData_BKP_28June2022Repository.Update(objvw_GetCensusAllData_BKP_28June2022);
   _unitOfWork.Commit();
 }
public void Deletevw_GetCensusAllData_BKP_28June2022(vw_GetCensusAllData_BKP_28June2022 objvw_GetCensusAllData_BKP_28June2022)
{
    _vw_GetCensusAllData_BKP_28June2022Repository.Delete(objvw_GetCensusAllData_BKP_28June2022);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetCensusAllData_BKP_28June2022Repository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetCensusAllData_BKP_28June2022Repository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetCensusAllData_BKP_28June2022Repository != null)
       {
           _vw_GetCensusAllData_BKP_28June2022Repository.Dispose();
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
 ~vw_GetCensusAllData_BKP_28June2022Service()
 {
     Dispose();
 }
}
}
