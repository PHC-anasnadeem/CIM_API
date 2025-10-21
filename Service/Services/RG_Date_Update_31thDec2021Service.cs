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
public class RG_Date_Update_31thDec2021Service : IRG_Date_Update_31thDec2021Service
{
private readonly IRG_Date_Update_31thDec2021Repository _RG_Date_Update_31thDec2021Repository;
private readonly IUnitofWork _unitOfWork;
public RG_Date_Update_31thDec2021Service(IRG_Date_Update_31thDec2021Repository objRG_Date_Update_31thDec2021Repository, IUnitofWork unitOfWork)
{
 _RG_Date_Update_31thDec2021Repository = objRG_Date_Update_31thDec2021Repository;
 _unitOfWork = unitOfWork;
}
#region IRG_Date_Update_31thDec2021Service Members
public IEnumerable<RG_Date_Update_31thDec2021> GetRG_Date_Update_31thDec2021s()
{
 return _RG_Date_Update_31thDec2021Repository.GetAll();
}
public IQueryable<RG_Date_Update_31thDec2021> GetRG_Date_Update_31thDec2021s(Expression<Func<RG_Date_Update_31thDec2021, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _RG_Date_Update_31thDec2021Repository.GetMany(where);
}
public RG_Date_Update_31thDec2021 GetRG_Date_Update_31thDec2021ById(int id)
{
 return _RG_Date_Update_31thDec2021Repository.GetById(id);
}
public void InsertRG_Date_Update_31thDec2021(RG_Date_Update_31thDec2021 objRG_Date_Update_31thDec2021)
{
_RG_Date_Update_31thDec2021Repository.Add(objRG_Date_Update_31thDec2021);
_unitOfWork.Commit();
}
public void InsertBulkRG_Date_Update_31thDec2021(IEnumerable<RG_Date_Update_31thDec2021> objRG_Date_Update_31thDec2021)
{
foreach (var item in objRG_Date_Update_31thDec2021)
{
 _RG_Date_Update_31thDec2021Repository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateRG_Date_Update_31thDec2021(RG_Date_Update_31thDec2021 objRG_Date_Update_31thDec2021)
{
   _RG_Date_Update_31thDec2021Repository.Update(objRG_Date_Update_31thDec2021);
   _unitOfWork.Commit();
 }
public void DeleteRG_Date_Update_31thDec2021(RG_Date_Update_31thDec2021 objRG_Date_Update_31thDec2021)
{
    _RG_Date_Update_31thDec2021Repository.Delete(objRG_Date_Update_31thDec2021);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _RG_Date_Update_31thDec2021Repository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _RG_Date_Update_31thDec2021Repository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_RG_Date_Update_31thDec2021Repository != null)
       {
           _RG_Date_Update_31thDec2021Repository.Dispose();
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
 ~RG_Date_Update_31thDec2021Service()
 {
     Dispose();
 }
}
}
