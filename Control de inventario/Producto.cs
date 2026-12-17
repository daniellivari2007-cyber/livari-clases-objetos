using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace ControlInventario
{
    public class frmInventario : Form
    {
        // Controles
        private TextBox txtCodigo, txtProducto, txtCosto, txtExistencia, txtMinimo, txtMovimiento;
        private RadioButton rbtEntrada, rbtSalida;
        private Label lblResultado;
        private Button btnRegistrar, btnAplicar, btnNuevo, btnSalir;
        private ErrorProvider errorProvider = new ErrorProvider();

        // Datos del producto registrado
        private string codigo, producto;
        private decimal costo;
        private int existencia, minimo;
        private bool registrado = false;

        public frmInventario()
        {
            Text = "Almacén La Económica - Inventario (frmInventario)";
            ClientSize = new Size(640, 250);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;

            CrearEtiqueta("Código:", 20, 23);
            txtCodigo = CrearTexto("txtCodigo", 110, 20, 100);
            txtCodigo.MaxLength = 3;

            CrearEtiqueta("Producto:", 235, 23);
            txtProducto = CrearTexto("txtProducto", 320, 20, 290);

            CrearEtiqueta("Costo:", 20, 63);
            txtCosto = CrearTexto("txtCosto", 110, 60, 100);

            CrearEtiqueta("Existencia:", 235, 63);
            txtExistencia = CrearTexto("txtExistencia", 320, 60, 90);

            CrearEtiqueta("Mínimo:", 440, 63);
            txtMinimo = CrearTexto("txtMinimo", 510, 60, 100);

            CrearEtiqueta("Movimiento:", 20, 103);
            txtMovimiento = CrearTexto("txtMovimiento", 110, 100, 100);

            rbtEntrada = new RadioButton { Name = "rbtEntrada", Text = "Entrada", Location = new Point(240, 100), AutoSize = true, Checked = true };
            rbtSalida = new RadioButton { Name = "rbtSalida", Text = "Salida", Location = new Point(330, 100), AutoSize = true };
            Controls.Add(rbtEntrada);
            Controls.Add(rbtSalida);

            lblResultado = CrearEtiqueta("", 20, 148);
            lblResultado.Font = new Font(Font, FontStyle.Bold);

            btnRegistrar = CrearBoton("Registrar", 20, btnRegistrar_Click);
            btnAplicar = CrearBoton("Aplicar", 150, btnAplicar_Click);
            btnNuevo = CrearBoton("Nuevo producto", 280, btnNuevo_Click);
            btnSalir = CrearBoton("Salir", 490, (s, e) => Close());

            FormClosing += frmInventario_FormClosing;
        }

        private Label CrearEtiqueta(string texto, int x, int y)
        {
            Label lbl = new Label { Text = texto, Location = new Point(x, y), AutoSize = true };
            Controls.Add(lbl);
            return lbl;
        }

        private TextBox CrearTexto(string nombre, int x, int y, int ancho)
        {
            TextBox txt = new TextBox { Name = nombre, Location = new Point(x, y), Width = ancho };
            Controls.Add(txt);
            return txt;
        }

        private Button CrearBoton(string texto, int x, EventHandler evento)
        {
            Button btn = new Button { Text = texto, Location = new Point(x, 190), Size = new Size(120, 35) };
            btn.Click += evento;
            Controls.Add(btn);
            return btn;
        }

        // ---------- REGISTRAR ----------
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
                errorProvider.SetError(txtExistencia, "La existencia debe ser un entero de 0 en adelante.");
                valido = false;
            }

            if (!int.TryParse(txtMinimo.Text, out int min) || min <= 0)
            {
                errorProvider.SetError(txtMinimo, "El mínimo debe ser un entero mayor que 0.");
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

        // ---------- APLICAR ----------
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
                errorProvider.SetError(txtMovimiento, "El movimiento debe ser un entero mayor que 0.");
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

                DialogResult respuesta = MessageBox.Show(
                    $"¿Confirma la salida de {movimiento} unidades?", "Confirmar salida",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (respuesta != DialogResult.Yes)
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

        // ---------- NUEVO PRODUCTO ----------
        private void btnNuevo_Click(object sender, EventArgs e)
        {
            foreach (TextBox txt in Controls.OfType<TextBox>())
                txt.Clear();

            errorProvider.Clear();
            lblResultado.Text = "";
            rbtEntrada.Checked = true;

            codigo = producto = "";
            costo = 0;
            existencia = minimo = 0;
            registrado = false;

            BloquearCampos(false);
            txtCodigo.Focus();
        }

        // ---------- SALIR ----------
        private void frmInventario_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult respuesta = MessageBox.Show("¿Desea salir de la aplicación?", "Salir",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            e.Cancel = respuesta != DialogResult.Yes;
        }

        // ---------- MÉTODOS AUXILIARES ----------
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

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmInventario());
        }
    }
}