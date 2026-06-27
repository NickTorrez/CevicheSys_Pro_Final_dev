using System.Drawing;
using System.Windows.Forms;

namespace CevicheSys_Pro_2.Helpers
{
    internal static class ResponsiveUi
    {
        private static readonly Color FormBackground = Color.FromArgb(244, 246, 249);
        private static readonly Color FocusBackground = Color.FromArgb(227, 242, 253);
        private static readonly Dictionary<string, string> SpanishHeaders = new(StringComparer.OrdinalIgnoreCase)
        {
            ["User_Id"] = "Id Usuario",
            ["Username"] = "Usuario",
            ["Password"] = "Contraseña",
            ["Role"] = "Rol",
            ["Enable"] = "Activo",
            ["Tax_Id"] = "Cédula/RUC",
            ["Supplier_Id"] = "Id Proveedor",
            ["Supplier_Name"] = "Proveedor",
            ["First_Name"] = "Nombre",
            ["Last_Name"] = "Apellido",
            ["Phone"] = "Teléfono",
            ["Email"] = "Correo",
            ["Address"] = "Dirección",
            ["Category_Id"] = "Id Categoría",
            ["Category_Name"] = "Categoría",
            ["Category"] = "Categoría",
            ["Product_Id"] = "Id Producto",
            ["Product_Name"] = "Producto",
            ["Current_Stock"] = "Stock Actual",
            ["Minimum_Stock"] = "Stock Mínimo",
            ["Expiration_Date"] = "Vencimiento",
            ["Dish_Id"] = "Id Platillo",
            ["Dish_Type"] = "Platillo",
            ["Size"] = "Tamaño",
            ["Price"] = "Precio",
            ["Is_Available"] = "Disponible",
            ["Expense_Id"] = "Id Gasto",
            ["Date"] = "Fecha",
            ["Concept"] = "Concepto",
            ["Amount"] = "Monto",
            ["Registered_By"] = "Registrado Por",
            ["Sale_Id"] = "Id Venta",
            ["Customer_Id"] = "Id Cliente",
            ["Customer"] = "Cliente",
            ["Payment_Method"] = "Método de Pago",
            ["Purchase_Type"] = "Tipo de Compra",
            ["Quantity"] = "Cantidad",
            ["Total_Amount"] = "Total",
            ["Calculated_Total"] = "Total Calculado",
            ["Auditor_User"] = "Usuario Auditor",
            ["Closure_Id"] = "Id Cierre",
            ["Closure_Date"] = "Fecha de Cierre",
            ["Closed_By"] = "Cerrado Por",
            ["Initial_Cash"] = "Efectivo Inicial",
            ["Calculated_Income"] = "Ingreso Calculado",
            ["Real_Cash"] = "Efectivo Real",
            ["Cash_Discrepancy"] = "Descuadre",
            ["Notes_Remarks"] = "Observaciones",
            ["Platillo"] = "Platillo",
            ["Tamaño"] = "Tamaño",
            ["Cantidad"] = "Cantidad",
            ["Precio"] = "Precio",
            ["Subtotal"] = "Subtotal"
        };

        public static void Apply(Form form, bool childModule = true)
        {
            form.SuspendLayout();
            form.AutoScaleMode = AutoScaleMode.Dpi;
            form.BackColor = FormBackground;
            form.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            form.MinimumSize = childModule ? new Size(900, 560) : new Size(720, 520);

            if (childModule)
            {
                form.FormBorderStyle = FormBorderStyle.None;
                form.Dock = DockStyle.Fill;
            }

            foreach (Control control in GetControls(form))
            {
                ApplyControlDefaults(control);
            }

            form.ResumeLayout(true);
        }

        public static void ApplyDialog(Form form, Size minimumSize)
        {
            Apply(form, childModule: false);
            form.MinimumSize = minimumSize;
            form.FormBorderStyle = FormBorderStyle.Sizable;
            form.MaximizeBox = true;
            form.StartPosition = FormStartPosition.CenterParent;
        }

        public static void ConfigureGrid(DataGridView grid)
        {
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.MultiSelect = false;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 91, 150);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 247, 250);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(209, 232, 255);
            grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(31, 41, 55);
            grid.DataBindingComplete -= Grid_DataBindingComplete;
            grid.DataBindingComplete += Grid_DataBindingComplete;
            AplicarEncabezadosEnEspañol(grid);
        }

        public static void AddFocusStyle(params Control[] controls)
        {
            foreach (Control control in controls.Where(c => c is not null))
            {
                control.Enter -= Control_Enter;
                control.Leave -= Control_Leave;
                control.Enter += Control_Enter;
                control.Leave += Control_Leave;
            }
        }

        private static void ApplyControlDefaults(Control control)
        {
            switch (control)
            {
                case DataGridView grid:
                    ConfigureGrid(grid);
                    break;
                case TableLayoutPanel table:
                    table.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
                    table.Padding = table.Padding == Padding.Empty ? new Padding(8) : table.Padding;
                    break;
                case FlowLayoutPanel flow:
                    flow.AutoScroll = true;
                    flow.WrapContents = true;
                    break;
                case Panel panel:
                    panel.AutoScroll = true;
                    break;
                case DateTimePicker dateTimePicker:
                    dateTimePicker.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                    if (dateTimePicker.Width > 0)
                    {
                        dateTimePicker.MinimumSize = new Size(dateTimePicker.Width, 0);
                        dateTimePicker.MaximumSize = new Size(dateTimePicker.Width, 0);
                    }
                    break;
                case TextBox or ComboBox or NumericUpDown:
                    control.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                    break;
                case Button button:
                    button.FlatStyle = FlatStyle.Flat;
                    button.FlatAppearance.BorderSize = 0;
                    button.Cursor = Cursors.Hand;
                    button.MinimumSize = new Size(110, 38);
                    break;
            }
        }

        private static IEnumerable<Control> GetControls(Control root)
        {
            foreach (Control child in root.Controls)
            {
                yield return child;

                foreach (Control nested in GetControls(child))
                    yield return nested;
            }
        }

        private static void Control_Enter(object? sender, EventArgs e)
        {
            if (sender is Control control && control.Enabled)
                control.BackColor = FocusBackground;
        }

        private static void Control_Leave(object? sender, EventArgs e)
        {
            if (sender is Control control && control.Enabled)
                control.BackColor = Color.White;
        }

        private static void Grid_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (sender is DataGridView grid)
                AplicarEncabezadosEnEspañol(grid);
        }

        private static void AplicarEncabezadosEnEspañol(DataGridView grid)
        {
            foreach (DataGridViewColumn column in grid.Columns)
            {
                string key = !string.IsNullOrWhiteSpace(column.DataPropertyName)
                    ? column.DataPropertyName
                    : column.Name;

                column.HeaderText = ObtenerEncabezadoEspañol(key, column.HeaderText);
            }
        }

        private static string ObtenerEncabezadoEspañol(string key, string currentHeader)
        {
            if (SpanishHeaders.TryGetValue(key, out string? translated))
                return translated;

            if (!string.IsNullOrWhiteSpace(currentHeader) && !currentHeader.Contains('_'))
                return currentHeader;

            string clean = string.IsNullOrWhiteSpace(key) ? currentHeader : key;
            clean = clean.Replace("_", " ").Trim();

            if (string.IsNullOrWhiteSpace(clean))
                return string.Empty;

            return string.Join(
                " ",
                clean.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                    .Select(word => char.ToUpperInvariant(word[0]) + word[1..].ToLowerInvariant()));
        }
    }
}
