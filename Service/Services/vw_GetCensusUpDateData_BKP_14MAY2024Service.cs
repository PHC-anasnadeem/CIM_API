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
public class vw_GetCensusUpDateData_BKP_14MAY2024Service : Ivw_GetCensusUpDateData_BKP_14MAY2024Service
{
private readonly Ivw_GetCensusUpDateData_BKP_14MAY2024Repository _vw_GetCensusUpDateData_BKP_14MAY2024Repository;
private readonly IUnitofWork _unitOfWork;
public vw_GetCensusUpDateData_BKP_14MAY2024Service(Ivw_GetCensusUpDateData_BKP_14MAY2024Repository objvw_GetCensusUpDateData_BKP_14MAY2024Repository, IUnitofWork unitOfWork)
{
 _vw_GetCensusUpDateData_BKP_14MAY2024Repository = objvw_GetCensusUpDateData_BKP_14MAY2024Repository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetCensusUpDateData_BKP_14MAY2024Service Members
public IEnumerable<vw_GetCensusUpDateData_BKP_14MAY2024> Getvw_GetCensusUpDateData_BKP_14MAY2024s()
{
 return _vw_GetCensusUpDateData_BKP_14MAY2024Repository.GetAll();
}
public IQueryable<vw_GetCensusUpDateData_BKP_14MAY2024> Getvw_GetCensusUpDateData_BKP_14MAY2024s(Expression<Func<vw_GetCensusUpDateData_BKP_14MAY2024, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetCensusUpDateData_BKP_14MAY2024Repository.GetMany(where);
}
public vw_GetCensusUpDateData_BKP_14MAY2024 Getvw_GetCensusUpDateData_BKP_14MAY2024ById(int id)
{
 return _vw_GetCensusUpDateData_BKP_14MAY2024Repository.GetById(id);
}
public void Insertvw_GetCensusUpDateData_BKP_14MAY2024(vw_GetCensusUpDateData_BKP_14MAY2024 objvw_GetCensusUpDateData_BKP_14MAY2024)
{
_vw_GetCensusUpDateData_BKP_14MAY2024Repository.Add(objvw_GetCensusUpDateData_BKP_14MAY2024);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetCensusUpDateData_BKP_14MAY2024(IEnumerable<vw_GetCensusUpDateData_BKP_14MAY2024> objvw_GetCensusUpDateData_BKP_14MAY2024)
{
foreach (var item in objvw_GetCensusUpDateData_BKP_14MAY2024)
{
 _vw_GetCensusUpDateData_BKP_14MAY2024Repository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetCensusUpDateData_BKP_14MAY2024(vw_GetCensusUpDateData_BKP_14MAY2024 objvw_GetCensusUpDateData_BKP_14MAY2024)
{
   _vw_GetCensusUpDateData_BKP_14MAY2024Repository.Update(objvw_GetCensusUpDateData_BKP_14MAY2024);
   _unitOfWork.Commit();
 }
public void Deletevw_GetCensusUpDateData_BKP_14MAY2024(vw_GetCensusUpDateData_BKP_14MAY2024 objvw_GetCensusUpDateData_BKP_14MAY2024)
{
    _vw_GetCensusUpDateData_BKP_14MAY2024Repository.Delete(objvw_GetCensusUpDateData_BKP_14MAY2024);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetCensusUpDateData_BKP_14MAY2024Repository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetCensusUpDateData_BKP_14MAY2024Repository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetCensusUpDateData_BKP_14MAY2024Repository != null)
       {
           _vw_GetCensusUpDateData_BKP_14MAY2024Repository.Dispose();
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
 ~vw_GetCensusUpDateData_BKP_14MAY2024Service()
 {
     Dispose();
 }
}
}
