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
public class tbl_UnRegHCEFromCensusSendThroughMobile_BKP24Nov2021Service : Itbl_UnRegHCEFromCensusSendThroughMobile_BKP24Nov2021Service
{
private readonly Itbl_UnRegHCEFromCensusSendThroughMobile_BKP24Nov2021Repository _tbl_UnRegHCEFromCensusSendThroughMobile_BKP24Nov2021Repository;
private readonly IUnitofWork _unitOfWork;
public tbl_UnRegHCEFromCensusSendThroughMobile_BKP24Nov2021Service(Itbl_UnRegHCEFromCensusSendThroughMobile_BKP24Nov2021Repository objtbl_UnRegHCEFromCensusSendThroughMobile_BKP24Nov2021Repository, IUnitofWork unitOfWork)
{
 _tbl_UnRegHCEFromCensusSendThroughMobile_BKP24Nov2021Repository = objtbl_UnRegHCEFromCensusSendThroughMobile_BKP24Nov2021Repository;
 _unitOfWork = unitOfWork;
}
#region Itbl_UnRegHCEFromCensusSendThroughMobile_BKP24Nov2021Service Members
public IEnumerable<tbl_UnRegHCEFromCensusSendThroughMobile_BKP24Nov2021> Gettbl_UnRegHCEFromCensusSendThroughMobile_BKP24Nov2021s()
{
 return _tbl_UnRegHCEFromCensusSendThroughMobile_BKP24Nov2021Repository.GetAll();
}
public IQueryable<tbl_UnRegHCEFromCensusSendThroughMobile_BKP24Nov2021> Gettbl_UnRegHCEFromCensusSendThroughMobile_BKP24Nov2021s(Expression<Func<tbl_UnRegHCEFromCensusSendThroughMobile_BKP24Nov2021, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tbl_UnRegHCEFromCensusSendThroughMobile_BKP24Nov2021Repository.GetMany(where);
}
public tbl_UnRegHCEFromCensusSendThroughMobile_BKP24Nov2021 Gettbl_UnRegHCEFromCensusSendThroughMobile_BKP24Nov2021ById(int id)
{
 return _tbl_UnRegHCEFromCensusSendThroughMobile_BKP24Nov2021Repository.GetById(id);
}
public void Inserttbl_UnRegHCEFromCensusSendThroughMobile_BKP24Nov2021(tbl_UnRegHCEFromCensusSendThroughMobile_BKP24Nov2021 objtbl_UnRegHCEFromCensusSendThroughMobile_BKP24Nov2021)
{
_tbl_UnRegHCEFromCensusSendThroughMobile_BKP24Nov2021Repository.Add(objtbl_UnRegHCEFromCensusSendThroughMobile_BKP24Nov2021);
_unitOfWork.Commit();
}
public void InsertBulktbl_UnRegHCEFromCensusSendThroughMobile_BKP24Nov2021(IEnumerable<tbl_UnRegHCEFromCensusSendThroughMobile_BKP24Nov2021> objtbl_UnRegHCEFromCensusSendThroughMobile_BKP24Nov2021)
{
foreach (var item in objtbl_UnRegHCEFromCensusSendThroughMobile_BKP24Nov2021)
{
 _tbl_UnRegHCEFromCensusSendThroughMobile_BKP24Nov2021Repository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatetbl_UnRegHCEFromCensusSendThroughMobile_BKP24Nov2021(tbl_UnRegHCEFromCensusSendThroughMobile_BKP24Nov2021 objtbl_UnRegHCEFromCensusSendThroughMobile_BKP24Nov2021)
{
   _tbl_UnRegHCEFromCensusSendThroughMobile_BKP24Nov2021Repository.Update(objtbl_UnRegHCEFromCensusSendThroughMobile_BKP24Nov2021);
   _unitOfWork.Commit();
 }
public void Deletetbl_UnRegHCEFromCensusSendThroughMobile_BKP24Nov2021(tbl_UnRegHCEFromCensusSendThroughMobile_BKP24Nov2021 objtbl_UnRegHCEFromCensusSendThroughMobile_BKP24Nov2021)
{
    _tbl_UnRegHCEFromCensusSendThroughMobile_BKP24Nov2021Repository.Delete(objtbl_UnRegHCEFromCensusSendThroughMobile_BKP24Nov2021);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tbl_UnRegHCEFromCensusSendThroughMobile_BKP24Nov2021Repository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tbl_UnRegHCEFromCensusSendThroughMobile_BKP24Nov2021Repository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tbl_UnRegHCEFromCensusSendThroughMobile_BKP24Nov2021Repository != null)
       {
           _tbl_UnRegHCEFromCensusSendThroughMobile_BKP24Nov2021Repository.Dispose();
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
 ~tbl_UnRegHCEFromCensusSendThroughMobile_BKP24Nov2021Service()
 {
     Dispose();
 }
}
}
