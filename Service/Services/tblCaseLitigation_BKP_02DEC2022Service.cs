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
public class tblCaseLitigation_BKP_02DEC2022Service : ItblCaseLitigation_BKP_02DEC2022Service
{
private readonly ItblCaseLitigation_BKP_02DEC2022Repository _tblCaseLitigation_BKP_02DEC2022Repository;
private readonly IUnitofWork _unitOfWork;
public tblCaseLitigation_BKP_02DEC2022Service(ItblCaseLitigation_BKP_02DEC2022Repository objtblCaseLitigation_BKP_02DEC2022Repository, IUnitofWork unitOfWork)
{
 _tblCaseLitigation_BKP_02DEC2022Repository = objtblCaseLitigation_BKP_02DEC2022Repository;
 _unitOfWork = unitOfWork;
}
#region ItblCaseLitigation_BKP_02DEC2022Service Members
public IEnumerable<tblCaseLitigation_BKP_02DEC2022> GettblCaseLitigation_BKP_02DEC2022s()
{
 return _tblCaseLitigation_BKP_02DEC2022Repository.GetAll();
}
public IQueryable<tblCaseLitigation_BKP_02DEC2022> GettblCaseLitigation_BKP_02DEC2022s(Expression<Func<tblCaseLitigation_BKP_02DEC2022, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblCaseLitigation_BKP_02DEC2022Repository.GetMany(where);
}
public tblCaseLitigation_BKP_02DEC2022 GettblCaseLitigation_BKP_02DEC2022ById(int id)
{
 return _tblCaseLitigation_BKP_02DEC2022Repository.GetById(id);
}
public void InserttblCaseLitigation_BKP_02DEC2022(tblCaseLitigation_BKP_02DEC2022 objtblCaseLitigation_BKP_02DEC2022)
{
_tblCaseLitigation_BKP_02DEC2022Repository.Add(objtblCaseLitigation_BKP_02DEC2022);
_unitOfWork.Commit();
}
public void InsertBulktblCaseLitigation_BKP_02DEC2022(IEnumerable<tblCaseLitigation_BKP_02DEC2022> objtblCaseLitigation_BKP_02DEC2022)
{
foreach (var item in objtblCaseLitigation_BKP_02DEC2022)
{
 _tblCaseLitigation_BKP_02DEC2022Repository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblCaseLitigation_BKP_02DEC2022(tblCaseLitigation_BKP_02DEC2022 objtblCaseLitigation_BKP_02DEC2022)
{
   _tblCaseLitigation_BKP_02DEC2022Repository.Update(objtblCaseLitigation_BKP_02DEC2022);
   _unitOfWork.Commit();
 }
public void DeletetblCaseLitigation_BKP_02DEC2022(tblCaseLitigation_BKP_02DEC2022 objtblCaseLitigation_BKP_02DEC2022)
{
    _tblCaseLitigation_BKP_02DEC2022Repository.Delete(objtblCaseLitigation_BKP_02DEC2022);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblCaseLitigation_BKP_02DEC2022Repository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblCaseLitigation_BKP_02DEC2022Repository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblCaseLitigation_BKP_02DEC2022Repository != null)
       {
           _tblCaseLitigation_BKP_02DEC2022Repository.Dispose();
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
 ~tblCaseLitigation_BKP_02DEC2022Service()
 {
     Dispose();
 }
}
}
