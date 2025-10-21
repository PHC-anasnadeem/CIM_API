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
public class tblMobileDataProvidedSource_BKP_18Apr2022Service : ItblMobileDataProvidedSource_BKP_18Apr2022Service
{
private readonly ItblMobileDataProvidedSource_BKP_18Apr2022Repository _tblMobileDataProvidedSource_BKP_18Apr2022Repository;
private readonly IUnitofWork _unitOfWork;
public tblMobileDataProvidedSource_BKP_18Apr2022Service(ItblMobileDataProvidedSource_BKP_18Apr2022Repository objtblMobileDataProvidedSource_BKP_18Apr2022Repository, IUnitofWork unitOfWork)
{
 _tblMobileDataProvidedSource_BKP_18Apr2022Repository = objtblMobileDataProvidedSource_BKP_18Apr2022Repository;
 _unitOfWork = unitOfWork;
}
#region ItblMobileDataProvidedSource_BKP_18Apr2022Service Members
public IEnumerable<tblMobileDataProvidedSource_BKP_18Apr2022> GettblMobileDataProvidedSource_BKP_18Apr2022s()
{
 return _tblMobileDataProvidedSource_BKP_18Apr2022Repository.GetAll();
}
public IQueryable<tblMobileDataProvidedSource_BKP_18Apr2022> GettblMobileDataProvidedSource_BKP_18Apr2022s(Expression<Func<tblMobileDataProvidedSource_BKP_18Apr2022, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblMobileDataProvidedSource_BKP_18Apr2022Repository.GetMany(where);
}
public tblMobileDataProvidedSource_BKP_18Apr2022 GettblMobileDataProvidedSource_BKP_18Apr2022ById(int id)
{
 return _tblMobileDataProvidedSource_BKP_18Apr2022Repository.GetById(id);
}
public void InserttblMobileDataProvidedSource_BKP_18Apr2022(tblMobileDataProvidedSource_BKP_18Apr2022 objtblMobileDataProvidedSource_BKP_18Apr2022)
{
_tblMobileDataProvidedSource_BKP_18Apr2022Repository.Add(objtblMobileDataProvidedSource_BKP_18Apr2022);
_unitOfWork.Commit();
}
public void InsertBulktblMobileDataProvidedSource_BKP_18Apr2022(IEnumerable<tblMobileDataProvidedSource_BKP_18Apr2022> objtblMobileDataProvidedSource_BKP_18Apr2022)
{
foreach (var item in objtblMobileDataProvidedSource_BKP_18Apr2022)
{
 _tblMobileDataProvidedSource_BKP_18Apr2022Repository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblMobileDataProvidedSource_BKP_18Apr2022(tblMobileDataProvidedSource_BKP_18Apr2022 objtblMobileDataProvidedSource_BKP_18Apr2022)
{
   _tblMobileDataProvidedSource_BKP_18Apr2022Repository.Update(objtblMobileDataProvidedSource_BKP_18Apr2022);
   _unitOfWork.Commit();
 }
public void DeletetblMobileDataProvidedSource_BKP_18Apr2022(tblMobileDataProvidedSource_BKP_18Apr2022 objtblMobileDataProvidedSource_BKP_18Apr2022)
{
    _tblMobileDataProvidedSource_BKP_18Apr2022Repository.Delete(objtblMobileDataProvidedSource_BKP_18Apr2022);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblMobileDataProvidedSource_BKP_18Apr2022Repository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblMobileDataProvidedSource_BKP_18Apr2022Repository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblMobileDataProvidedSource_BKP_18Apr2022Repository != null)
       {
           _tblMobileDataProvidedSource_BKP_18Apr2022Repository.Dispose();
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
 ~tblMobileDataProvidedSource_BKP_18Apr2022Service()
 {
     Dispose();
 }
}
}
