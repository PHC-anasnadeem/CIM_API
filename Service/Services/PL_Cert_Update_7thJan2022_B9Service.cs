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
public class PL_Cert_Update_7thJan2022_B9Service : IPL_Cert_Update_7thJan2022_B9Service
{
private readonly IPL_Cert_Update_7thJan2022_B9Repository _PL_Cert_Update_7thJan2022_B9Repository;
private readonly IUnitofWork _unitOfWork;
public PL_Cert_Update_7thJan2022_B9Service(IPL_Cert_Update_7thJan2022_B9Repository objPL_Cert_Update_7thJan2022_B9Repository, IUnitofWork unitOfWork)
{
 _PL_Cert_Update_7thJan2022_B9Repository = objPL_Cert_Update_7thJan2022_B9Repository;
 _unitOfWork = unitOfWork;
}
#region IPL_Cert_Update_7thJan2022_B9Service Members
public IEnumerable<PL_Cert_Update_7thJan2022_B9> GetPL_Cert_Update_7thJan2022_B9s()
{
 return _PL_Cert_Update_7thJan2022_B9Repository.GetAll();
}
public IQueryable<PL_Cert_Update_7thJan2022_B9> GetPL_Cert_Update_7thJan2022_B9s(Expression<Func<PL_Cert_Update_7thJan2022_B9, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _PL_Cert_Update_7thJan2022_B9Repository.GetMany(where);
}
public PL_Cert_Update_7thJan2022_B9 GetPL_Cert_Update_7thJan2022_B9ById(int id)
{
 return _PL_Cert_Update_7thJan2022_B9Repository.GetById(id);
}
public void InsertPL_Cert_Update_7thJan2022_B9(PL_Cert_Update_7thJan2022_B9 objPL_Cert_Update_7thJan2022_B9)
{
_PL_Cert_Update_7thJan2022_B9Repository.Add(objPL_Cert_Update_7thJan2022_B9);
_unitOfWork.Commit();
}
public void InsertBulkPL_Cert_Update_7thJan2022_B9(IEnumerable<PL_Cert_Update_7thJan2022_B9> objPL_Cert_Update_7thJan2022_B9)
{
foreach (var item in objPL_Cert_Update_7thJan2022_B9)
{
 _PL_Cert_Update_7thJan2022_B9Repository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatePL_Cert_Update_7thJan2022_B9(PL_Cert_Update_7thJan2022_B9 objPL_Cert_Update_7thJan2022_B9)
{
   _PL_Cert_Update_7thJan2022_B9Repository.Update(objPL_Cert_Update_7thJan2022_B9);
   _unitOfWork.Commit();
 }
public void DeletePL_Cert_Update_7thJan2022_B9(PL_Cert_Update_7thJan2022_B9 objPL_Cert_Update_7thJan2022_B9)
{
    _PL_Cert_Update_7thJan2022_B9Repository.Delete(objPL_Cert_Update_7thJan2022_B9);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _PL_Cert_Update_7thJan2022_B9Repository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _PL_Cert_Update_7thJan2022_B9Repository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_PL_Cert_Update_7thJan2022_B9Repository != null)
       {
           _PL_Cert_Update_7thJan2022_B9Repository.Dispose();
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
 ~PL_Cert_Update_7thJan2022_B9Service()
 {
     Dispose();
 }
}
}
