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
public class tblmobileteam_BKP_20Dec2021Service : Itblmobileteam_BKP_20Dec2021Service
{
private readonly Itblmobileteam_BKP_20Dec2021Repository _tblmobileteam_BKP_20Dec2021Repository;
private readonly IUnitofWork _unitOfWork;
public tblmobileteam_BKP_20Dec2021Service(Itblmobileteam_BKP_20Dec2021Repository objtblmobileteam_BKP_20Dec2021Repository, IUnitofWork unitOfWork)
{
 _tblmobileteam_BKP_20Dec2021Repository = objtblmobileteam_BKP_20Dec2021Repository;
 _unitOfWork = unitOfWork;
}
#region Itblmobileteam_BKP_20Dec2021Service Members
public IEnumerable<tblmobileteam_BKP_20Dec2021> Gettblmobileteam_BKP_20Dec2021s()
{
 return _tblmobileteam_BKP_20Dec2021Repository.GetAll();
}
public IQueryable<tblmobileteam_BKP_20Dec2021> Gettblmobileteam_BKP_20Dec2021s(Expression<Func<tblmobileteam_BKP_20Dec2021, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblmobileteam_BKP_20Dec2021Repository.GetMany(where);
}
public tblmobileteam_BKP_20Dec2021 Gettblmobileteam_BKP_20Dec2021ById(int id)
{
 return _tblmobileteam_BKP_20Dec2021Repository.GetById(id);
}
public void Inserttblmobileteam_BKP_20Dec2021(tblmobileteam_BKP_20Dec2021 objtblmobileteam_BKP_20Dec2021)
{
_tblmobileteam_BKP_20Dec2021Repository.Add(objtblmobileteam_BKP_20Dec2021);
_unitOfWork.Commit();
}
public void InsertBulktblmobileteam_BKP_20Dec2021(IEnumerable<tblmobileteam_BKP_20Dec2021> objtblmobileteam_BKP_20Dec2021)
{
foreach (var item in objtblmobileteam_BKP_20Dec2021)
{
 _tblmobileteam_BKP_20Dec2021Repository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatetblmobileteam_BKP_20Dec2021(tblmobileteam_BKP_20Dec2021 objtblmobileteam_BKP_20Dec2021)
{
   _tblmobileteam_BKP_20Dec2021Repository.Update(objtblmobileteam_BKP_20Dec2021);
   _unitOfWork.Commit();
 }
public void Deletetblmobileteam_BKP_20Dec2021(tblmobileteam_BKP_20Dec2021 objtblmobileteam_BKP_20Dec2021)
{
    _tblmobileteam_BKP_20Dec2021Repository.Delete(objtblmobileteam_BKP_20Dec2021);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblmobileteam_BKP_20Dec2021Repository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblmobileteam_BKP_20Dec2021Repository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblmobileteam_BKP_20Dec2021Repository != null)
       {
           _tblmobileteam_BKP_20Dec2021Repository.Dispose();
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
 ~tblmobileteam_BKP_20Dec2021Service()
 {
     Dispose();
 }
}
}
