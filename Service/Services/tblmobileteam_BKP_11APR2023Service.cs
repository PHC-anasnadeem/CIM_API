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
public class tblmobileteam_BKP_11APR2023Service : Itblmobileteam_BKP_11APR2023Service
{
private readonly Itblmobileteam_BKP_11APR2023Repository _tblmobileteam_BKP_11APR2023Repository;
private readonly IUnitofWork _unitOfWork;
public tblmobileteam_BKP_11APR2023Service(Itblmobileteam_BKP_11APR2023Repository objtblmobileteam_BKP_11APR2023Repository, IUnitofWork unitOfWork)
{
 _tblmobileteam_BKP_11APR2023Repository = objtblmobileteam_BKP_11APR2023Repository;
 _unitOfWork = unitOfWork;
}
#region Itblmobileteam_BKP_11APR2023Service Members
public IEnumerable<tblmobileteam_BKP_11APR2023> Gettblmobileteam_BKP_11APR2023s()
{
 return _tblmobileteam_BKP_11APR2023Repository.GetAll();
}
public IQueryable<tblmobileteam_BKP_11APR2023> Gettblmobileteam_BKP_11APR2023s(Expression<Func<tblmobileteam_BKP_11APR2023, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblmobileteam_BKP_11APR2023Repository.GetMany(where);
}
public tblmobileteam_BKP_11APR2023 Gettblmobileteam_BKP_11APR2023ById(int id)
{
 return _tblmobileteam_BKP_11APR2023Repository.GetById(id);
}
public void Inserttblmobileteam_BKP_11APR2023(tblmobileteam_BKP_11APR2023 objtblmobileteam_BKP_11APR2023)
{
_tblmobileteam_BKP_11APR2023Repository.Add(objtblmobileteam_BKP_11APR2023);
_unitOfWork.Commit();
}
public void InsertBulktblmobileteam_BKP_11APR2023(IEnumerable<tblmobileteam_BKP_11APR2023> objtblmobileteam_BKP_11APR2023)
{
foreach (var item in objtblmobileteam_BKP_11APR2023)
{
 _tblmobileteam_BKP_11APR2023Repository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatetblmobileteam_BKP_11APR2023(tblmobileteam_BKP_11APR2023 objtblmobileteam_BKP_11APR2023)
{
   _tblmobileteam_BKP_11APR2023Repository.Update(objtblmobileteam_BKP_11APR2023);
   _unitOfWork.Commit();
 }
public void Deletetblmobileteam_BKP_11APR2023(tblmobileteam_BKP_11APR2023 objtblmobileteam_BKP_11APR2023)
{
    _tblmobileteam_BKP_11APR2023Repository.Delete(objtblmobileteam_BKP_11APR2023);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblmobileteam_BKP_11APR2023Repository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblmobileteam_BKP_11APR2023Repository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblmobileteam_BKP_11APR2023Repository != null)
       {
           _tblmobileteam_BKP_11APR2023Repository.Dispose();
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
 ~tblmobileteam_BKP_11APR2023Service()
 {
     Dispose();
 }
}
}
