using System.Globalization;

namespace Control_de_inventario
{
    public partial class frmInventario : Form
    {
        private string codigo = "", producto = "";
        private decimal costo;
        private int existencia, minimo;
        private bool registrado = false;

        public frmInventario()
        {
            InitializeComponent();
            lblResultado.Text = "";
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            errorProvider.Clear();
            bool valido = true;

            string cod = txtCodigo.Text.Trim();
            if (cod.Length != 3 || !cod.All(c => c >= '0' && c <= '9'))
            {
                errorProvider.SetError(txtCodigo, "El código debe tener 3 dígitos.");
                valido = false;
            }

            if (string.IsNullOrWhiteSpace(txtProducto.Text))
            {
                errorProvider.SetError(txtProducto, "Escriba el nombre del producto.");
                valido = false;
            }

            if (!decimal.TryParse(txtCosto.Text, NumberStyles.AllowDecimalPoint,
                    CultureInfo.InvariantCulture, out decimal cos) || cos <= 0)
            {
                errorProvider.SetError(txtCosto, "El costo debe ser un decimal mayor que 0.");
                valido = false;
            }

            if (!int.TryParse(txtExistencia.Text, out int exi) || exi < 0)
            {
                errorProvider.SetError(txtExistencia, "Debe ser un entero de 0 en adelante.");
                valido = false;
            }

            if (!int.TryParse(txtMinimo.Text, out int min) || min <= 0)
            {
                errorProvider.SetError(txtMinimo, "Debe ser un entero mayor que 0.");
                valido = false;
            }

            if (!valido)
            {
                MostrarError("Hay campos inválidos.");
                return;
            }

            codigo = cod;
            producto = txtProducto.Text.Trim();
            costo = cos;
            existencia = exi;
            minimo = min;
            registrado = true;

            MostrarResultado();
            BloquearCampos(true);

            MessageBox.Show($"Producto {codigo} - {producto} registrado.", "Información",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            VerificarReposicion();
        }

        private void btnAplicar_Click(object sender, EventArgs e)
        {
            if (!registrado)
            {
                MessageBox.Show("Primero debe registrar un producto.", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            errorProvider.Clear();

            if (!int.TryParse(txtMovimiento.Text, out int movimiento) || movimiento <= 0)
            {
                errorProvider.SetError(txtMovimiento, "Debe ser un entero mayor que 0.");
                MostrarError("Hay campos inválidos.");
                return;
            }

            if (rbtSalida.Checked)
            {
                if (movimiento > existencia)
                {
                    errorProvider.SetError(txtMovimiento, "La salida supera la existencia.");
                    MostrarError($"La salida supera la existencia ({existencia}).");
                    return;
                }

                if (MessageBox.Show($"¿Confirma la salida de {movimiento} unidades?", "Confirmar salida",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                existencia -= movimiento;
            }
            else
            {
                existencia += movimiento;
            }

            MostrarResultado();
            txtMovimiento.Clear();

            MessageBox.Show("Movimiento aplicado.", "Información",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            VerificarReposicion();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            foreach (TextBox txt in Controls.OfType<TextBox>())
                txt.Clear();

            errorProvider.Clear();
            lblResultado.Text = "";
            rbtEntrada.Checked = true;
            registrado = false;
            BloquearCampos(false);
            txtCodigo.Focus();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void frmInventario_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = MessageBox.Show("¿Desea salir de la aplicación?", "Salir",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes;
        }

        private void MostrarResultado()
        {
            decimal valor = existencia * costo;
            lblResultado.Text = $"Existencia actual: {existencia}     Valor del inventario: RD$ " +
                                valor.ToString("N2", CultureInfo.InvariantCulture);
        }

        private void VerificarReposicion()
        {
            if (existencia <= minimo)
            {
                MessageBox.Show($"Debe reponer {producto}. Existencia: {existencia}, mínimo: {minimo}.",
                    "Producto por reponer", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BloquearCampos(bool bloquear)
        {
            txtCodigo.ReadOnly = bloquear;
            txtProducto.ReadOnly = bloquear;
            txtCosto.ReadOnly = bloquear;
            txtExistencia.ReadOnly = bloquear;
            txtMinimo.ReadOnly = bloquear;
            btnRegistrar.Enabled = !bloquear;
        }

        private void MostrarError(string mensaje)
        {
            MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}