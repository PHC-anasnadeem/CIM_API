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
public class tblmobileteam_BKP_19JULY2022Service : Itblmobileteam_BKP_19JULY2022Service
{
private readonly Itblmobileteam_BKP_19JULY2022Repository _tblmobileteam_BKP_19JULY2022Repository;
private readonly IUnitofWork _unitOfWork;
public tblmobileteam_BKP_19JULY2022Service(Itblmobileteam_BKP_19JULY2022Repository objtblmobileteam_BKP_19JULY2022Repository, IUnitofWork unitOfWork)
{
 _tblmobileteam_BKP_19JULY2022Repository = objtblmobileteam_BKP_19JULY2022Repository;
 _unitOfWork = unitOfWork;
}
#region Itblmobileteam_BKP_19JULY2022Service Members
public IEnumerable<tblmobileteam_BKP_19JULY2022> Gettblmobileteam_BKP_19JULY2022s()
{
 return _tblmobileteam_BKP_19JULY2022Repository.GetAll();
}
public IQueryable<tblmobileteam_BKP_19JULY2022> Gettblmobileteam_BKP_19JULY2022s(Expression<Func<tblmobileteam_BKP_19JULY2022, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblmobileteam_BKP_19JULY2022Repository.GetMany(where);
}
public tblmobileteam_BKP_19JULY2022 Gettblmobileteam_BKP_19JULY2022ById(int id)
{
 return _tblmobileteam_BKP_19JULY2022Repository.GetById(id);
}
public void Inserttblmobileteam_BKP_19JULY2022(tblmobileteam_BKP_19JULY2022 objtblmobileteam_BKP_19JULY2022)
{
_tblmobileteam_BKP_19JULY2022Repository.Add(objtblmobileteam_BKP_19JULY2022);
_unitOfWork.Commit();
}
public void InsertBulktblmobileteam_BKP_19JULY2022(IEnumerable<tblmobileteam_BKP_19JULY2022> objtblmobileteam_BKP_19JULY2022)
{
foreach (var item in objtblmobileteam_BKP_19JULY2022)
{
 _tblmobileteam_BKP_19JULY2022Repository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatetblmobileteam_BKP_19JULY2022(tblmobileteam_BKP_19JULY2022 objtblmobileteam_BKP_19JULY2022)
{
   _tblmobileteam_BKP_19JULY2022Repository.Update(objtblmobileteam_BKP_19JULY2022);
   _unitOfWork.Commit();
 }
public void Deletetblmobileteam_BKP_19JULY2022(tblmobileteam_BKP_19JULY2022 objtblmobileteam_BKP_19JULY2022)
{
    _tblmobileteam_BKP_19JULY2022Repository.Delete(objtblmobileteam_BKP_19JULY2022);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblmobileteam_BKP_19JULY2022Repository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblmobileteam_BKP_19JULY2022Repository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblmobileteam_BKP_19JULY2022Repository != null)
       {
           _tblmobileteam_BKP_19JULY2022Repository.Dispose();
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
 ~tblmobileteam_BKP_19JULY2022Service()
 {
     Dispose();
 }
}
}
