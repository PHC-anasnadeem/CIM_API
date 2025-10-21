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
public class vw_GetAllHcspDatabase_BKP_20FEB2023Service : Ivw_GetAllHcspDatabase_BKP_20FEB2023Service
{
private readonly Ivw_GetAllHcspDatabase_BKP_20FEB2023Repository _vw_GetAllHcspDatabase_BKP_20FEB2023Repository;
private readonly IUnitofWork _unitOfWork;
public vw_GetAllHcspDatabase_BKP_20FEB2023Service(Ivw_GetAllHcspDatabase_BKP_20FEB2023Repository objvw_GetAllHcspDatabase_BKP_20FEB2023Repository, IUnitofWork unitOfWork)
{
 _vw_GetAllHcspDatabase_BKP_20FEB2023Repository = objvw_GetAllHcspDatabase_BKP_20FEB2023Repository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetAllHcspDatabase_BKP_20FEB2023Service Members
public IEnumerable<vw_GetAllHcspDatabase_BKP_20FEB2023> Getvw_GetAllHcspDatabase_BKP_20FEB2023s()
{
 return _vw_GetAllHcspDatabase_BKP_20FEB2023Repository.GetAll();
}
public IQueryable<vw_GetAllHcspDatabase_BKP_20FEB2023> Getvw_GetAllHcspDatabase_BKP_20FEB2023s(Expression<Func<vw_GetAllHcspDatabase_BKP_20FEB2023, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetAllHcspDatabase_BKP_20FEB2023Repository.GetMany(where);
}
public vw_GetAllHcspDatabase_BKP_20FEB2023 Getvw_GetAllHcspDatabase_BKP_20FEB2023ById(int id)
{
 return _vw_GetAllHcspDatabase_BKP_20FEB2023Repository.GetById(id);
}
public void Insertvw_GetAllHcspDatabase_BKP_20FEB2023(vw_GetAllHcspDatabase_BKP_20FEB2023 objvw_GetAllHcspDatabase_BKP_20FEB2023)
{
_vw_GetAllHcspDatabase_BKP_20FEB2023Repository.Add(objvw_GetAllHcspDatabase_BKP_20FEB2023);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetAllHcspDatabase_BKP_20FEB2023(IEnumerable<vw_GetAllHcspDatabase_BKP_20FEB2023> objvw_GetAllHcspDatabase_BKP_20FEB2023)
{
foreach (var item in objvw_GetAllHcspDatabase_BKP_20FEB2023)
{
 _vw_GetAllHcspDatabase_BKP_20FEB2023Repository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetAllHcspDatabase_BKP_20FEB2023(vw_GetAllHcspDatabase_BKP_20FEB2023 objvw_GetAllHcspDatabase_BKP_20FEB2023)
{
   _vw_GetAllHcspDatabase_BKP_20FEB2023Repository.Update(objvw_GetAllHcspDatabase_BKP_20FEB2023);
   _unitOfWork.Commit();
 }
public void Deletevw_GetAllHcspDatabase_BKP_20FEB2023(vw_GetAllHcspDatabase_BKP_20FEB2023 objvw_GetAllHcspDatabase_BKP_20FEB2023)
{
    _vw_GetAllHcspDatabase_BKP_20FEB2023Repository.Delete(objvw_GetAllHcspDatabase_BKP_20FEB2023);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetAllHcspDatabase_BKP_20FEB2023Repository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetAllHcspDatabase_BKP_20FEB2023Repository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetAllHcspDatabase_BKP_20FEB2023Repository != null)
       {
           _vw_GetAllHcspDatabase_BKP_20FEB2023Repository.Dispose();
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
 ~vw_GetAllHcspDatabase_BKP_20FEB2023Service()
 {
     Dispose();
 }
}
}
