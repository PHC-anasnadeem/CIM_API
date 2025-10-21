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
public class tblComplaint_ConvictionType_DesignatedService : ItblComplaint_ConvictionType_DesignatedService
{
private readonly ItblComplaint_ConvictionType_DesignatedRepository _tblComplaint_ConvictionType_DesignatedRepository;
private readonly IUnitofWork _unitOfWork;
public tblComplaint_ConvictionType_DesignatedService(ItblComplaint_ConvictionType_DesignatedRepository objtblComplaint_ConvictionType_DesignatedRepository, IUnitofWork unitOfWork)
{
 _tblComplaint_ConvictionType_DesignatedRepository = objtblComplaint_ConvictionType_DesignatedRepository;
 _unitOfWork = unitOfWork;
}
#region ItblComplaint_ConvictionType_DesignatedService Members
public IEnumerable<tblComplaint_ConvictionType_Designated> GettblComplaint_ConvictionType_Designateds()
{
 return _tblComplaint_ConvictionType_DesignatedRepository.GetAll();
}
public IQueryable<tblComplaint_ConvictionType_Designated> GettblComplaint_ConvictionType_Designateds(Expression<Func<tblComplaint_ConvictionType_Designated, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblComplaint_ConvictionType_DesignatedRepository.GetMany(where);
}
public tblComplaint_ConvictionType_Designated GettblComplaint_ConvictionType_DesignatedById(int id)
{
 return _tblComplaint_ConvictionType_DesignatedRepository.GetById(id);
}
public void InserttblComplaint_ConvictionType_Designated(tblComplaint_ConvictionType_Designated objtblComplaint_ConvictionType_Designated)
{
_tblComplaint_ConvictionType_DesignatedRepository.Add(objtblComplaint_ConvictionType_Designated);
_unitOfWork.Commit();
}
public void InsertBulktblComplaint_ConvictionType_Designated(IEnumerable<tblComplaint_ConvictionType_Designated> objtblComplaint_ConvictionType_Designated)
{
foreach (var item in objtblComplaint_ConvictionType_Designated)
{
 _tblComplaint_ConvictionType_DesignatedRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblComplaint_ConvictionType_Designated(tblComplaint_ConvictionType_Designated objtblComplaint_ConvictionType_Designated)
{
   _tblComplaint_ConvictionType_DesignatedRepository.Update(objtblComplaint_ConvictionType_Designated);
   _unitOfWork.Commit();
 }
public void DeletetblComplaint_ConvictionType_Designated(tblComplaint_ConvictionType_Designated objtblComplaint_ConvictionType_Designated)
{
    _tblComplaint_ConvictionType_DesignatedRepository.Delete(objtblComplaint_ConvictionType_Designated);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblComplaint_ConvictionType_DesignatedRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblComplaint_ConvictionType_DesignatedRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblComplaint_ConvictionType_DesignatedRepository != null)
       {
           _tblComplaint_ConvictionType_DesignatedRepository.Dispose();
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
 ~tblComplaint_ConvictionType_DesignatedService()
 {
     Dispose();
 }
}
}
