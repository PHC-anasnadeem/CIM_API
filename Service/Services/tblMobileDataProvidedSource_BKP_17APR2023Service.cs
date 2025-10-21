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
public class tblMobileDataProvidedSource_BKP_17APR2023Service : ItblMobileDataProvidedSource_BKP_17APR2023Service
{
private readonly ItblMobileDataProvidedSource_BKP_17APR2023Repository _tblMobileDataProvidedSource_BKP_17APR2023Repository;
private readonly IUnitofWork _unitOfWork;
public tblMobileDataProvidedSource_BKP_17APR2023Service(ItblMobileDataProvidedSource_BKP_17APR2023Repository objtblMobileDataProvidedSource_BKP_17APR2023Repository, IUnitofWork unitOfWork)
{
 _tblMobileDataProvidedSource_BKP_17APR2023Repository = objtblMobileDataProvidedSource_BKP_17APR2023Repository;
 _unitOfWork = unitOfWork;
}
#region ItblMobileDataProvidedSource_BKP_17APR2023Service Members
public IEnumerable<tblMobileDataProvidedSource_BKP_17APR2023> GettblMobileDataProvidedSource_BKP_17APR2023s()
{
 return _tblMobileDataProvidedSource_BKP_17APR2023Repository.GetAll();
}
public IQueryable<tblMobileDataProvidedSource_BKP_17APR2023> GettblMobileDataProvidedSource_BKP_17APR2023s(Expression<Func<tblMobileDataProvidedSource_BKP_17APR2023, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblMobileDataProvidedSource_BKP_17APR2023Repository.GetMany(where);
}
public tblMobileDataProvidedSource_BKP_17APR2023 GettblMobileDataProvidedSource_BKP_17APR2023ById(int id)
{
 return _tblMobileDataProvidedSource_BKP_17APR2023Repository.GetById(id);
}
public void InserttblMobileDataProvidedSource_BKP_17APR2023(tblMobileDataProvidedSource_BKP_17APR2023 objtblMobileDataProvidedSource_BKP_17APR2023)
{
_tblMobileDataProvidedSource_BKP_17APR2023Repository.Add(objtblMobileDataProvidedSource_BKP_17APR2023);
_unitOfWork.Commit();
}
public void InsertBulktblMobileDataProvidedSource_BKP_17APR2023(IEnumerable<tblMobileDataProvidedSource_BKP_17APR2023> objtblMobileDataProvidedSource_BKP_17APR2023)
{
foreach (var item in objtblMobileDataProvidedSource_BKP_17APR2023)
{
 _tblMobileDataProvidedSource_BKP_17APR2023Repository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblMobileDataProvidedSource_BKP_17APR2023(tblMobileDataProvidedSource_BKP_17APR2023 objtblMobileDataProvidedSource_BKP_17APR2023)
{
   _tblMobileDataProvidedSource_BKP_17APR2023Repository.Update(objtblMobileDataProvidedSource_BKP_17APR2023);
   _unitOfWork.Commit();
 }
public void DeletetblMobileDataProvidedSource_BKP_17APR2023(tblMobileDataProvidedSource_BKP_17APR2023 objtblMobileDataProvidedSource_BKP_17APR2023)
{
    _tblMobileDataProvidedSource_BKP_17APR2023Repository.Delete(objtblMobileDataProvidedSource_BKP_17APR2023);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblMobileDataProvidedSource_BKP_17APR2023Repository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblMobileDataProvidedSource_BKP_17APR2023Repository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblMobileDataProvidedSource_BKP_17APR2023Repository != null)
       {
           _tblMobileDataProvidedSource_BKP_17APR2023Repository.Dispose();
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
 ~tblMobileDataProvidedSource_BKP_17APR2023Service()
 {
     Dispose();
 }
}
}
