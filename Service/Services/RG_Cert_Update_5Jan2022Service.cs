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
public class RG_Cert_Update_5Jan2022Service : IRG_Cert_Update_5Jan2022Service
{
private readonly IRG_Cert_Update_5Jan2022Repository _RG_Cert_Update_5Jan2022Repository;
private readonly IUnitofWork _unitOfWork;
public RG_Cert_Update_5Jan2022Service(IRG_Cert_Update_5Jan2022Repository objRG_Cert_Update_5Jan2022Repository, IUnitofWork unitOfWork)
{
 _RG_Cert_Update_5Jan2022Repository = objRG_Cert_Update_5Jan2022Repository;
 _unitOfWork = unitOfWork;
}
#region IRG_Cert_Update_5Jan2022Service Members
public IEnumerable<RG_Cert_Update_5Jan2022> GetRG_Cert_Update_5Jan2022s()
{
 return _RG_Cert_Update_5Jan2022Repository.GetAll();
}
public IQueryable<RG_Cert_Update_5Jan2022> GetRG_Cert_Update_5Jan2022s(Expression<Func<RG_Cert_Update_5Jan2022, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _RG_Cert_Update_5Jan2022Repository.GetMany(where);
}
public RG_Cert_Update_5Jan2022 GetRG_Cert_Update_5Jan2022ById(int id)
{
 return _RG_Cert_Update_5Jan2022Repository.GetById(id);
}
public void InsertRG_Cert_Update_5Jan2022(RG_Cert_Update_5Jan2022 objRG_Cert_Update_5Jan2022)
{
_RG_Cert_Update_5Jan2022Repository.Add(objRG_Cert_Update_5Jan2022);
_unitOfWork.Commit();
}
public void InsertBulkRG_Cert_Update_5Jan2022(IEnumerable<RG_Cert_Update_5Jan2022> objRG_Cert_Update_5Jan2022)
{
foreach (var item in objRG_Cert_Update_5Jan2022)
{
 _RG_Cert_Update_5Jan2022Repository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateRG_Cert_Update_5Jan2022(RG_Cert_Update_5Jan2022 objRG_Cert_Update_5Jan2022)
{
   _RG_Cert_Update_5Jan2022Repository.Update(objRG_Cert_Update_5Jan2022);
   _unitOfWork.Commit();
 }
public void DeleteRG_Cert_Update_5Jan2022(RG_Cert_Update_5Jan2022 objRG_Cert_Update_5Jan2022)
{
    _RG_Cert_Update_5Jan2022Repository.Delete(objRG_Cert_Update_5Jan2022);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _RG_Cert_Update_5Jan2022Repository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _RG_Cert_Update_5Jan2022Repository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_RG_Cert_Update_5Jan2022Repository != null)
       {
           _RG_Cert_Update_5Jan2022Repository.Dispose();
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
 ~RG_Cert_Update_5Jan2022Service()
 {
     Dispose();
 }
}
}
