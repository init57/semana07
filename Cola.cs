using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace colas
{
    public class Cola
    {
        Nodo inicio = new Nodo();
        Nodo final = new Nodo();
        public Cola()
        {
            inicio = null;
            final = null;
        }
        public void Encolar(string valor)
        {
            Nodo nuevo = new Nodo();
            nuevo.nombre = valor;
            nuevo.siguiente = null;
            if (inicio == null)
            {
                inicio = nuevo;
                final = nuevo;
            }
            else
            {
                final.siguiente = nuevo;
                final = nuevo;
            }
            MessageBox.Show(nuevo.nombre);
        }
        public string Mostrar()
        {
            Nodo temporal = inicio;
            string cadena = "";
            while (temporal != null)
            {
                cadena = cadena+ temporal.nombre;
                temporal = temporal.siguiente;
            }
            MessageBox.Show(cadena);
            return cadena;
        }
        public void Desencolar()
        {
            if(inicio == null)
            {
                final.siguiente = null;
                MessageBox.Show("La cola esta vacia");
            }
            else if (inicio != null)
            {
                Nodo temporal = inicio;
                inicio = inicio.siguiente;
                MessageBox.Show(temporal.nombre);
            }
            MessageBox.Show("cola vacia");
        }
        public string Eliminar()
        {
            string cadena = "";
            if (inicio == null)
            {
                MessageBox.Show("La cola esta vacia");
                
            }
            else
            {
                Nodo temporal = inicio;
                while (temporal != null)
                {
                    cadena += temporal.nombre;
                    temporal = temporal.siguiente;
                    inicio = null;
                }
                MessageBox.Show(cadena);
                
            }
            return cadena;
        }
    }
}
