using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Repaso_U1
{



    public partial class Form1 : Form
    {

        List<Empleado> empleados = new List<Empleado>();    
        

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LeerEmpleado();
            Mostrar();

            NoEmpleados.Value = empleados.Count + 1;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void LeerEmpleado()
        {

            

                //Guardamos en una variable el nombre del archivo que abrimos
                string fileName = @"Empleados.txt";

            if (File.Exists(fileName))
            {
                //Abrimos el archivo, en este caso lo abrimos para lectura
                FileStream stream = new FileStream(fileName, FileMode.Open, FileAccess.Read);
                StreamReader reader = new StreamReader(stream);


                while (reader.Peek() > -1)

                {
                    //Lee 1 empleado del archivo en cada vuelta del ciclo 
                    Empleado empleado = new Empleado();
                    empleado.NoEmpleado = Convert.ToInt16(reader.ReadLine());
                    empleado.Nombre = reader.ReadLine();
                    empleado.Apellido = reader.ReadLine();
                    empleado.Sueldohora1 = Convert.ToDecimal(reader.ReadLine());

                    //Guardar el empleado en la lista
                    empleados.Add(empleado);

                }


                reader.Close();
            }
        }



        private void GuardarEmpleado()
        {
            FileStream stream = new FileStream(@"Empleados.txt", FileMode.OpenOrCreate, FileAccess.Write);
           
            StreamWriter writer = new StreamWriter(stream);

            foreach (var empleado in empleados)
            {
                
                writer.WriteLine(empleado.NoEmpleado);
                writer.WriteLine(empleado.Nombre);
                writer.WriteLine(empleado.Apellido);
                writer.WriteLine(empleado.Sueldohora1);
            }

            // writer.WriteLine(texto);

            writer.Close();
        }

        private void Mostrar()
        {
            dataGridView1.DataSource = null; 
            dataGridView1.DataSource = empleados;
        }

        private void buttonIngreso_Click(object sender, EventArgs e)
        {
            Empleado empleado = new Empleado();
            empleado.NoEmpleado = Convert.ToInt16(NoEmpleados.Value);
            empleado.Nombre = textBoxNombre.Text;
            empleado.Apellido = textBoxApellido.Text;

            //Guardar al empleado en la lista de empleados
            empleados.Add(empleado);
            //Guardar lista de empleados en el archivo
            GuardarEmpleado();

            //Mostrar en pantalla
            Mostrar();
       
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void NoEmpleados_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
