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
public interface ItblTHQ_DHQMedicalEquipmentService : IDisposable
{
 IEnumerable<tblTHQ_DHQMedicalEquipment> GettblTHQ_DHQMedicalEquipments();
IQueryable<tblTHQ_DHQMedicalEquipment> GettblTHQ_DHQMedicalEquipments(Expression<Func<tblTHQ_DHQMedicalEquipment, bool>> where);
tblTHQ_DHQMedicalEquipment GettblTHQ_DHQMedicalEquipmentById(int id);
void InserttblTHQ_DHQMedicalEquipment(tblTHQ_DHQMedicalEquipment objtblTHQ_DHQMedicalEquipment);
void InsertBulktblTHQ_DHQMedicalEquipment(IEnumerable<tblTHQ_DHQMedicalEquipment> objtblTHQ_DHQMedicalEquipment);
void UpdatetblTHQ_DHQMedicalEquipment(tblTHQ_DHQMedicalEquipment objtblTHQ_DHQMedicalEquipment);
void DeletetblTHQ_DHQMedicalEquipment(tblTHQ_DHQMedicalEquipment objtblTHQ_DHQMedicalEquipment);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
