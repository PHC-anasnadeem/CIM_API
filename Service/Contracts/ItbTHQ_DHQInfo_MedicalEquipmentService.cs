using System;
using System.Collections.Generic;
using DataAccess.BLL;
using System.Collections;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Linq.Expressions;
using System.Linq;
namespace Service.Contracts
{
public interface ItbTHQ_DHQInfo_MedicalEquipmentService : IDisposable
{
 IEnumerable<tbTHQ_DHQInfo_MedicalEquipment> GettbTHQ_DHQInfo_MedicalEquipments();
IQueryable<tbTHQ_DHQInfo_MedicalEquipment> GettbTHQ_DHQInfo_MedicalEquipments(Expression<Func<tbTHQ_DHQInfo_MedicalEquipment, bool>> where);
tbTHQ_DHQInfo_MedicalEquipment GettbTHQ_DHQInfo_MedicalEquipmentById(int id);
void InserttbTHQ_DHQInfo_MedicalEquipment(tbTHQ_DHQInfo_MedicalEquipment objtbTHQ_DHQInfo_MedicalEquipment);
void InsertBulktbTHQ_DHQInfo_MedicalEquipment(IEnumerable<tbTHQ_DHQInfo_MedicalEquipment> objtbTHQ_DHQInfo_MedicalEquipment);
void UpdatetbTHQ_DHQInfo_MedicalEquipment(tbTHQ_DHQInfo_MedicalEquipment objtbTHQ_DHQInfo_MedicalEquipment);
void DeletetbTHQ_DHQInfo_MedicalEquipment(tbTHQ_DHQInfo_MedicalEquipment objtbTHQ_DHQInfo_MedicalEquipment);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
