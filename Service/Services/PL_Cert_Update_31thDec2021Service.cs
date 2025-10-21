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
public class PL_Cert_Update_31thDec2021Service : IPL_Cert_Update_31thDec2021Service
{
private readonly IPL_Cert_Update_31thDec2021Repository _PL_Cert_Update_31thDec2021Repository;
private readonly IUnitofWork _unitOfWork;
public PL_Cert_Update_31thDec2021Service(IPL_Cert_Update_31thDec2021Repository objPL_Cert_Update_31thDec2021Repository, IUnitofWork unitOfWork)
{
 _PL_Cert_Update_31thDec2021Repository = objPL_Cert_Update_31thDec2021Repository;
 _unitOfWork = unitOfWork;
}
#region IPL_Cert_Update_31thDec2021Service Members
public IEnumerable<PL_Cert_Update_31thDec2021> GetPL_Cert_Update_31thDec2021s()
{
 return _PL_Cert_Update_31thDec2021Repository.GetAll();
}
public IQueryable<PL_Cert_Update_31thDec2021> GetPL_Cert_Update_31thDec2021s(Expression<Func<PL_Cert_Update_31thDec2021, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _PL_Cert_Update_31thDec2021Repository.GetMany(where);
}
public PL_Cert_Update_31thDec2021 GetPL_Cert_Update_31thDec2021ById(int id)
{
 return _PL_Cert_Update_31thDec2021Repository.GetById(id);
}
public void InsertPL_Cert_Update_31thDec2021(PL_Cert_Update_31thDec2021 objPL_Cert_Update_31thDec2021)
{
_PL_Cert_Update_31thDec2021Repository.Add(objPL_Cert_Update_31thDec2021);
_unitOfWork.Commit();
}
public void InsertBulkPL_Cert_Update_31thDec2021(IEnumerable<PL_Cert_Update_31thDec2021> objPL_Cert_Update_31thDec2021)
{
foreach (var item in objPL_Cert_Update_31thDec2021)
{
 _PL_Cert_Update_31thDec2021Repository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatePL_Cert_Update_31thDec2021(PL_Cert_Update_31thDec2021 objPL_Cert_Update_31thDec2021)
{
   _PL_Cert_Update_31thDec2021Repository.Update(objPL_Cert_Update_31thDec2021);
   _unitOfWork.Commit();
 }
public void DeletePL_Cert_Update_31thDec2021(PL_Cert_Update_31thDec2021 objPL_Cert_Update_31thDec2021)
{
    _PL_Cert_Update_31thDec2021Repository.Delete(objPL_Cert_Update_31thDec2021);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _PL_Cert_Update_31thDec2021Repository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _PL_Cert_Update_31thDec2021Repository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_PL_Cert_Update_31thDec2021Repository != null)
       {
           _PL_Cert_Update_31thDec2021Repository.Dispose();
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
 ~PL_Cert_Update_31thDec2021Service()
 {
     Dispose();
 }
}
}
