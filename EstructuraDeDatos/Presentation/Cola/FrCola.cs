using EstructuraDeDatos.Domain;
using EstructuraDeDatos.DynamicStructure;
using EstructuraDeDatos.Infraestructure;
using EstructuraDeDatos.Tools;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace EstructuraDeDatos.Presentation.Cola
{
    public partial class FrCola : Form
    {
        private RepositorioEstudiantes _repositorioEstudiante;
        private Cola<Turno<Estudiante>> _turnos;
        private Turno<Estudiante> _turnoActual;
        public FrCola()
        {
            InitializeComponent();
            _turnos = new Cola<Turno<Estudiante>>();
            _repositorioEstudiante = RepositorioEstudiantes.GetInstance("estudiantes.txt");
            UpdateAtencion();
        }

        private void UpdateTable()
        {
            tableTurnos.Rows.Clear();

            foreach (var turno in _turnos)
            {
                tableTurnos.Rows.Add([turno.IdTurno, turno.Owner.Id, turno.Owner.Nombre]);
            }
        }

        private void UpdateAtencion()
        {
            //lblTurnoCount.Text = _turnos.Count.ToString();
            lblTurnoCount.Text = $"{_turnos.Count}";
            lblNextTurno.Text = _turnos.Peek()?.Owner.Nombre;
            lblTurnoId.Text = _turnoActual?.IdTurno.ToString();
            lblTurnoName.Text = _turnoActual?.Owner.Nombre;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (Tool.IsNumeric(txtDocumento.Text))
            {
                Estudiante? estudiante = _repositorioEstudiante.GetById(long.Parse(txtDocumento.Text));
                if (estudiante != null)
                {
                    if (!_turnos.Exists(
                        (Turno<Estudiante> turno) => estudiante.Id == turno.Owner.Id
                    ))
                    {
                        Turno<Estudiante> turno = new Turno<Estudiante>(estudiante);
                        _turnos.EnQueue(turno);
                        UpdateTable();
                        UpdateAtencion();
                        MessageBox.Show("Turno asignado exitosamente");
                    }
                    else
                    {
                        MessageBox.Show($"El estudiante con el documento {estudiante.Id} ya se encuentra en la cola");
                    }
                }
                else
                {
                    MessageBox.Show($"Estudiantes con el documento {txtDocumento.Text} no exite");
                }
            }
            else
            {
                MessageBox.Show("Ingrese un valor Numericoc");
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (!_turnos.IsEmpty)
            {
                _turnoActual = _turnos.DeQueue()!;
                UpdateTable();
            } else
            {
                _turnoActual = null;
            }
            UpdateAtencion();
        }
    }
}
