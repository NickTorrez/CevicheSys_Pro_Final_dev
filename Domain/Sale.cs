using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using CevicheSys_Pro_2.Services.Persistence;

namespace CevicheSys_Pro_2
{
    /// <summary>
    /// Registra la cabecera general y datos transaccionales de cada venta efectuada.
    /// </summary>
    public class Sale
    {
        #region Properties
        public int Sale_Id { get; set; }
        public int? Customer_Id { get; set; }
        public string Payment_Method { get; set; } = string.Empty;
        public string Purchase_Type { get; set; } = string.Empty;
        public decimal Total_Amount { get; set; } = 0m;
        public DateTime Record_Date { get; set; } = DateTime.Now;
        public int User_Id { get; set; }
        public bool Enable { get; set; } = true;
        #endregion

        #region Constructors
        public Sale() { }
        #endregion

        #region Persistence Methods
        /// <summary>
        /// Inserta la cabecera de la venta y sus detalles correspondientes.
        /// </summary>
        public int ProcessSaleWithDetails(List<SaleDetail> details)
        {
            string masterQuery = @"INSERT INTO Sale (User_Id, Customer_Id, Payment_Method, Purchase_Type, Total_Amount, Record_Date, Enable) 
                                   VALUES (@UserId, @CustomerId, @PaymentMethod, @PurchaseType, @TotalAmount, @RecordDate, 1)";

            string detailQuery = "INSERT INTO Sale_Detail (Dish_Id, Sale_Id, Quantity, Enable) VALUES (@DishId, @SaleId, @Quantity, 1)";
            SqlParameter[] masterParams = new SqlParameter[]
            {
                new SqlParameter("@UserId", SqlDbType.Int) { Value = this.User_Id },
                new SqlParameter("@CustomerId", SqlDbType.Int) { Value = (object?)this.Customer_Id ?? DBNull.Value },
                new SqlParameter("@PaymentMethod", SqlDbType.VarChar, 20) { Value = this.Payment_Method.Trim() },
                new SqlParameter("@PurchaseType", SqlDbType.VarChar, 20) { Value = this.Purchase_Type.Trim() },
                new SqlParameter("@TotalAmount", SqlDbType.Decimal) { Value = this.Total_Amount },
                new SqlParameter("@RecordDate", SqlDbType.DateTime) { Value = this.Record_Date }
            };

            List<SqlParameter[]> detailParameterSets = new List<SqlParameter[]>();
            foreach (SaleDetail item in details)
            {
                detailParameterSets.Add(new SqlParameter[]
                {
                    new SqlParameter("@DishId", SqlDbType.Int) { Value = item.Dish_Id },
                    new SqlParameter("@SaleId", SqlDbType.Int) { Value = 0 },
                    new SqlParameter("@Quantity", SqlDbType.Int) { Value = item.Quantity }
                });
            }

            using InsertCommand insert = new InsertCommand();
            int generatedSaleId = insert.ExecuteInsertWithDetailsTransaction(masterQuery, masterParams, detailQuery, detailParameterSets);

            foreach (SaleDetail item in details)
                item.Sale_Id = generatedSaleId;

            return generatedSaleId;
        }
        /// <summary>
        /// Realiza la anulación lógica de una venta en la base de datos cambiando su estado de disponibilidad.
        /// </summary>
        /// <param name="saleId">Identificador único de la venta a anular.</param>
        /// <param name="auditorUser">Usuario administrador que ejecuta la acción.</param>
        /// <returns>Número de filas afectadas en la base de datos.</returns>
        public int AnnulSale(int saleId, string auditorUser)
        {
            // Al ser una eliminación lógica, el estándar dicta el uso de UPDATE en lugar de DELETE
            string sql = @"UPDATE Sale 
                   SET Enable = 0
                   WHERE Sale_Id = @SaleId AND Enable = 1;";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@SaleId", SqlDbType.Int) { Value = saleId }
            };

            using (UpdateCommand update = new UpdateCommand())
            {
                return update.ExecuteUpdate(sql, parameters);
            }
        }

        #endregion
    }
}
