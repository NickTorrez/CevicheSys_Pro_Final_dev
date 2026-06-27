using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using CevicheSys_Pro_2.Services.Persistence;

namespace CevicheSys_Pro_2
{
    /// <summary>
    /// Almacena los productos finales disponibles en el menú configurados por tamaño y costo comercial.
    /// </summary>
    public class Dish
    {
        #region Properties
        public int Dish_Id { get; set; }
        public string Dish_Type { get; set; } = string.Empty;
        public string Size { get; set; } = string.Empty;
        public decimal Price { get; set; } = 0m;
        public bool Is_Available { get; set; } = true;
        public bool Enable { get; set; } = true;
        #endregion

        #region Constructors
        public Dish() 
        {
 
        }

        public Dish(int dishId, string dishType, string size, decimal price, bool isAvailable, bool enable = true)
        {
            Dish_Id = dishId;
            Dish_Type = dishType;
            Size = size;
            Price = price;
            Is_Available = isAvailable;
            Enable = enable;
        }

        #endregion

        #region Persistence Methods
        public bool ExistsByTypeAndSize(string type, string size, int currentId = 0)
        {
            string sql = "SELECT CASE WHEN EXISTS(SELECT 1 FROM Dish WHERE Dish_Type = @Type AND Size = @Size AND Dish_Id <> @Id AND Enable = 1) THEN 1 ELSE 0 END";
            using SelectQuery select = new SelectQuery();
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Type", SqlDbType.VarChar, 50) { Value = type.Trim() },
                new SqlParameter("@Size", SqlDbType.VarChar, 30) { Value = size.Trim() },
                new SqlParameter("@Id", SqlDbType.Int) { Value = currentId }
            };
            return select.IsDuplicate(sql, parameters);
        }

        public DataTable ListAllDishes()
        {
            return ExecuteDishSelect(includeAvailability: true);
        }

        public DataTable ListDishesForPointOfSale()
        {
            DataTable dishes = ExecuteDishSelect(includeAvailability: true);

            if (dishes.Columns.Contains("Is_Available"))
            {
                List<DataRow> unavailableRows = new List<DataRow>();
                foreach (DataRow row in dishes.Rows)
                {
                    if (row["Is_Available"] != DBNull.Value && !Convert.ToBoolean(row["Is_Available"]))
                        unavailableRows.Add(row);
                }

                foreach (DataRow row in unavailableRows)
                    dishes.Rows.Remove(row);
            }

            return dishes;
        }

        public int InsertDish()
        {
            string sql = @"INSERT INTO Dish (Dish_Type, Size, Price, Is_Available, Enable) 
                           VALUES (@Type, @Size, @Price, @Available, 1)";
            using InsertCommand insert = new InsertCommand();
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Type", SqlDbType.VarChar, 50) { Value = this.Dish_Type.Trim() },
                new SqlParameter("@Size", SqlDbType.VarChar, 30) { Value = this.Size.Trim() },
                new SqlParameter("@Price", SqlDbType.Decimal) { Value = this.Price },
                new SqlParameter("@Available", SqlDbType.Bit) { Value = this.Is_Available }
            };

            try
            {
                return insert.ExecuteInsert(sql, parameters);
            }
            catch (Exception ex) when (IsInvalidColumn(ex, "Is_Available"))
            {
                string fallbackSql = @"INSERT INTO Dish (Dish_Type, Size, Price, Enable) 
                                       VALUES (@Type, @Size, @Price, 1)";
                SqlParameter[] fallbackParameters = new SqlParameter[]
                {
                    new SqlParameter("@Type", SqlDbType.VarChar, 50) { Value = this.Dish_Type.Trim() },
                    new SqlParameter("@Size", SqlDbType.VarChar, 30) { Value = this.Size.Trim() },
                    new SqlParameter("@Price", SqlDbType.Decimal) { Value = this.Price }
                };

                return insert.ExecuteInsert(fallbackSql, fallbackParameters);
            }
        }

        public int UpdateDish()
        {
            string sql = @"UPDATE Dish SET Dish_Type = @Type, Size = @Size, Price = @Price, Is_Available = @Available 
                           WHERE Dish_Id = @Id AND Enable = 1";
            using UpdateCommand update = new UpdateCommand();
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Id", SqlDbType.Int) { Value = this.Dish_Id },
                new SqlParameter("@Type", SqlDbType.VarChar, 50) { Value = this.Dish_Type.Trim() },
                new SqlParameter("@Size", SqlDbType.VarChar, 30) { Value = this.Size.Trim() },
                new SqlParameter("@Price", SqlDbType.Decimal) { Value = this.Price },
                new SqlParameter("@Available", SqlDbType.Bit) { Value = this.Is_Available }
            };
            try
            {
                return update.ExecuteUpdate(sql, parameters);
            }
            catch (Exception ex) when (IsInvalidColumn(ex, "Is_Available"))
            {
                string fallbackSql = @"UPDATE Dish SET Dish_Type = @Type, Size = @Size, Price = @Price
                                       WHERE Dish_Id = @Id AND Enable = 1";
                SqlParameter[] fallbackParameters = new SqlParameter[]
                {
                    new SqlParameter("@Id", SqlDbType.Int) { Value = this.Dish_Id },
                    new SqlParameter("@Type", SqlDbType.VarChar, 50) { Value = this.Dish_Type.Trim() },
                    new SqlParameter("@Size", SqlDbType.VarChar, 30) { Value = this.Size.Trim() },
                    new SqlParameter("@Price", SqlDbType.Decimal) { Value = this.Price }
                };

                return update.ExecuteUpdate(fallbackSql, fallbackParameters);
            }
        }

        public int DeleteDish()
        {
            string sql = "UPDATE Dish SET Enable = 0 WHERE Dish_Id = @Id";
            using DeleteCommand delete = new DeleteCommand();
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Id", SqlDbType.Int) { Value = this.Dish_Id }
            };
            return delete.ExecuteDelete(sql, parameters);
        }

        private static DataTable ExecuteDishSelect(bool includeAvailability)
        {
            string sql = includeAvailability
                ? "SELECT Dish_Id, Dish_Type, Size, Price, Is_Available, Enable FROM Dish WHERE Enable = 1 ORDER BY Dish_Type, Size"
                : "SELECT Dish_Id, Dish_Type, Size, Price, CAST(1 AS bit) AS Is_Available, Enable FROM Dish WHERE Enable = 1 ORDER BY Dish_Type, Size";

            using SelectQuery select = new SelectQuery();

            try
            {
                return select.ExecuteSelect(sql);
            }
            catch (Exception ex) when (includeAvailability && IsInvalidColumn(ex, "Is_Available"))
            {
                return ExecuteDishSelect(includeAvailability: false);
            }
        }

        private static bool IsInvalidColumn(Exception ex, string columnName)
        {
            string message = ex.ToString();
            return message.Contains("Invalid column name", StringComparison.OrdinalIgnoreCase)
                && message.Contains(columnName, StringComparison.OrdinalIgnoreCase);
        }
        #endregion
    }
}
