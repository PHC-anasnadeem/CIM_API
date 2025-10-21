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
public class tblMobileImages_BKP_30June2022Service : ItblMobileImages_BKP_30June2022Service
{
private readonly ItblMobileImages_BKP_30June2022Repository _tblMobileImages_BKP_30June2022Repository;
private readonly IUnitofWork _unitOfWork;
public tblMobileImages_BKP_30June2022Service(ItblMobileImages_BKP_30June2022Repository objtblMobileImages_BKP_30June2022Repository, IUnitofWork unitOfWork)
{
 _tblMobileImages_BKP_30June2022Repository = objtblMobileImages_BKP_30June2022Repository;
 _unitOfWork = unitOfWork;
}
#region ItblMobileImages_BKP_30June2022Service Members
public IEnumerable<tblMobileImages_BKP_30June2022> GettblMobileImages_BKP_30June2022s()
{
 return _tblMobileImages_BKP_30June2022Repository.GetAll();
}
public IQueryable<tblMobileImages_BKP_30June2022> GettblMobileImages_BKP_30June2022s(Expression<Func<tblMobileImages_BKP_30June2022, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblMobileImages_BKP_30June2022Repository.GetMany(where);
}
public tblMobileImages_BKP_30June2022 GettblMobileImages_BKP_30June2022ById(int id)
{
 return _tblMobileImages_BKP_30June2022Repository.GetById(id);
}
public void InserttblMobileImages_BKP_30June2022(tblMobileImages_BKP_30June2022 objtblMobileImages_BKP_30June2022)
{
_tblMobileImages_BKP_30June2022Repository.Add(objtblMobileImages_BKP_30June2022);
_unitOfWork.Commit();
}
public void InsertBulktblMobileImages_BKP_30June2022(IEnumerable<tblMobileImages_BKP_30June2022> objtblMobileImages_BKP_30June2022)
{
foreach (var item in objtblMobileImages_BKP_30June2022)
{
 _tblMobileImages_BKP_30June2022Repository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblMobileImages_BKP_30June2022(tblMobileImages_BKP_30June2022 objtblMobileImages_BKP_30June2022)
{
   _tblMobileImages_BKP_30June2022Repository.Update(objtblMobileImages_BKP_30June2022);
   _unitOfWork.Commit();
 }
public void DeletetblMobileImages_BKP_30June2022(tblMobileImages_BKP_30June2022 objtblMobileImages_BKP_30June2022)
{
    _tblMobileImages_BKP_30June2022Repository.Delete(objtblMobileImages_BKP_30June2022);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblMobileImages_BKP_30June2022Repository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblMobileImages_BKP_30June2022Repository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblMobileImages_BKP_30June2022Repository != null)
       {
           _tblMobileImages_BKP_30June2022Repository.Dispose();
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
 ~tblMobileImages_BKP_30June2022Service()
 {
     Dispose();
 }
}
}
