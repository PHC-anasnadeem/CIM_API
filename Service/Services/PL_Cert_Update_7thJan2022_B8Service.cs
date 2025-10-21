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
public class PL_Cert_Update_7thJan2022_B8Service : IPL_Cert_Update_7thJan2022_B8Service
{
private readonly IPL_Cert_Update_7thJan2022_B8Repository _PL_Cert_Update_7thJan2022_B8Repository;
private readonly IUnitofWork _unitOfWork;
public PL_Cert_Update_7thJan2022_B8Service(IPL_Cert_Update_7thJan2022_B8Repository objPL_Cert_Update_7thJan2022_B8Repository, IUnitofWork unitOfWork)
{
 _PL_Cert_Update_7thJan2022_B8Repository = objPL_Cert_Update_7thJan2022_B8Repository;
 _unitOfWork = unitOfWork;
}
#region IPL_Cert_Update_7thJan2022_B8Service Members
public IEnumerable<PL_Cert_Update_7thJan2022_B8> GetPL_Cert_Update_7thJan2022_B8s()
{
 return _PL_Cert_Update_7thJan2022_B8Repository.GetAll();
}
public IQueryable<PL_Cert_Update_7thJan2022_B8> GetPL_Cert_Update_7thJan2022_B8s(Expression<Func<PL_Cert_Update_7thJan2022_B8, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _PL_Cert_Update_7thJan2022_B8Repository.GetMany(where);
}
public PL_Cert_Update_7thJan2022_B8 GetPL_Cert_Update_7thJan2022_B8ById(int id)
{
 return _PL_Cert_Update_7thJan2022_B8Repository.GetById(id);
}
public void InsertPL_Cert_Update_7thJan2022_B8(PL_Cert_Update_7thJan2022_B8 objPL_Cert_Update_7thJan2022_B8)
{
_PL_Cert_Update_7thJan2022_B8Repository.Add(objPL_Cert_Update_7thJan2022_B8);
_unitOfWork.Commit();
}
public void InsertBulkPL_Cert_Update_7thJan2022_B8(IEnumerable<PL_Cert_Update_7thJan2022_B8> objPL_Cert_Update_7thJan2022_B8)
{
foreach (var item in objPL_Cert_Update_7thJan2022_B8)
{
 _PL_Cert_Update_7thJan2022_B8Repository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatePL_Cert_Update_7thJan2022_B8(PL_Cert_Update_7thJan2022_B8 objPL_Cert_Update_7thJan2022_B8)
{
   _PL_Cert_Update_7thJan2022_B8Repository.Update(objPL_Cert_Update_7thJan2022_B8);
   _unitOfWork.Commit();
 }
public void DeletePL_Cert_Update_7thJan2022_B8(PL_Cert_Update_7thJan2022_B8 objPL_Cert_Update_7thJan2022_B8)
{
    _PL_Cert_Update_7thJan2022_B8Repository.Delete(objPL_Cert_Update_7thJan2022_B8);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _PL_Cert_Update_7thJan2022_B8Repository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _PL_Cert_Update_7thJan2022_B8Repository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_PL_Cert_Update_7thJan2022_B8Repository != null)
       {
           _PL_Cert_Update_7thJan2022_B8Repository.Dispose();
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
 ~PL_Cert_Update_7thJan2022_B8Service()
 {
     Dispose();
 }
}
}
