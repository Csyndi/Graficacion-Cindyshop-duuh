using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using System.IO;
    //las librerias son las clases que  ayudan a crear objetos

namespace ProyectoIntegrador
{
    public partial class Form1/*objeto*/ : Form//clase, los dos puntos me dicen objeto: y clase
    {
        //definir/declaracion objetos para dibujar(dentro de la clase)
        //objeto para dibujar contornos, lapices
        public Pen lapiz;//se va a crear de la clase Pen
        //crear 3 lapices adicionales para los 3 cuadrantes
        public Pen lapiz2;
        public Pen lapiz3;
        public Pen lapiz4;
        public Pen lapiz5;
        //objeto que dibuja objetos rellenos 
        public SolidBrush brocha;
        public SolidBrush brocha2;
        public SolidBrush brocha3;
        //falta la hoja,lona o canva:
        //lona para dibujar
        public Graphics canva;
        //tenemos que crear otra lona que se quede con la imagen
        //la lona para guardar
        public Graphics canvaGuardar;
        //todos estos son objtos visuales
        //la lona no se ve en el formulario pero está
        //variable que define que opcion
        public int opcion;
        //variable tipo color
        public Color colores;
        //variable tipo random
        public Random aleatorio;
        public Bitmap imagen;
        public PrintDocument documento;
        //guardar un punto
        public Point punto1;
        //variable contador que es entera
        public int conta;
        //declaramos el arreglo publico
        public Point[] mispuntos;
        //declarar objetos de entrada/salida
        //para archivos
        public StreamReader lector;
        public StreamWriter escritor;

        public Form1()//este es el constructor que se llama igual que la clase y crea el objeto
        {
            InitializeComponent();
        }

        private void abrirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //openFileDialog1.Filter = "Archivo JPG|*.JPG|Archivo PNG|*.PNG|Archivo de texto|*.TXT";
            //abre la ventana de abrir 
            //openFileDialog1.ShowDialog(this);   //muestrame el dialogo del objeto filedialog

        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //salir de la aplicacion
            Application.Exit();
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            
            //poner en filtro 
            saveFileDialog1.Filter = "Archivo JPG|*.JPG|Archivo PNG|*.PNG|Archivo de texto|*.TXT";
            saveFileDialog1.ShowDialog(this);//siempre que hay parentesis: funcion o metodo
            //guardar el archivo
            //va primero el filtro luego la ventana, sino no aparece
            DialogResult msgbtn=saveFileDialog1.ShowDialog();
            //checamos cual boto escogimos en la ventana
            if (msgbtn==DialogResult.OK)
            {//guardar el archivo
             //filename es una propiedad del objeto saveFileDialog
             //ventana de mensaje
             // MessageBox.Show("El archivo se guardó en: "+saveFileDialog1.FileName.ToString(),"Información de guardar");
                imagen.Save(saveFileDialog1.FileName, System.Drawing.Imaging.ImageFormat.Jpeg);
                MessageBox.Show("El archivo se guardó en: " + saveFileDialog1.FileName.ToString(), "Información de guardar", MessageBoxButtons.OK, MessageBoxIcon.Information);

                if (opcion == 6)
                {
                    //guardar los puntos del listbox1 en un archivo de texto 
                    //ciclo para pasar del listbox al escritor 
                    //crear el escritor 
                    escritor = new StreamWriter(saveFileDialog1.FileName.ToString());
                    for (int i = 0; i < listBox1.Items.Count; i++)//stream=flujo
                    {
                        escritor.WriteLine(listBox1.Items[i].ToString());

                    }
                    //cerrar el archivo para que crarlo 
                    escritor.Close();

                }
                else
                {
                    //cuando se de cancelar boton
                    MessageBox.Show("Archivo no guardado, cancelacion de operacion");
                }
            }
            
            


        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Archivo JPG|*.JPG|Archivo PNG|*.PNG|Archivo de texto|*.TXT";
            openFileDialog1.ShowDialog();
        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

            //creo los objetos, porque ya existe el contenedor 
            //los objetos se crean en la memoria
            lapiz = new Pen/*nombre de la clase pero es constructor porque lleva ()*/(Color.PeachPuff);//como sé que es un constructor?: tiene parentesis, siempre
            lapiz2 = new Pen(Color.PeachPuff);
            lapiz3 = new Pen(Color.PeachPuff);
            lapiz4 = new Pen(Color.PeachPuff);
            lapiz5 = new Pen(Color.Black);//color ejes
            brocha = new SolidBrush(Color.PeachPuff);//Plum
            brocha2 = new SolidBrush(Color.PeachPuff);
            brocha3 = new SolidBrush(Color.PeachPuff);

            canva = CreateGraphics();

            //crear los objetos color y random
            colores = new Color();//es constructor porque tiene el mismo nombre que la clase y tiene parentesis
            aleatorio = new Random();
            //objeto que se quedará con la imagen del dibujo
            imagen = new Bitmap(this.Width, this.Height);
            //esta clase tiene 12 constructores dif, lon que los diferencia son los parametros 
            canvaGuardar = Graphics.FromImage(imagen);//estamos creando la lona que se va a quedar con una imagen, y la otra es nomas para dibujar
            documento = new PrintDocument();
            //vistaPrevia = new PrintPreviewDialog();
            punto1 = new Point(this.Width, this.Height);
            //poner color de fondo por default 
            this.BackColor = Color.White;
            canva.Clear(Color.White);//se ve pero no se guarda
            canvaGuardar.Clear(Color.White);//se guarda pero no se ve  
            //creamos el arreglo tipo puntos
             //mispuntos=new Point[0];
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)//los argumentos del mouse que se quedan en e, es un parametro que no hice, y me devuelve e. y se genera cada que muevo el mouse
        {
            if (opcion == 6)
            {
                //no se necesita el boton izquierdo para saber la posicion
                label1.Visible = true;
                label2.Visible = true;
                label1.Text=e.X.ToString();
                label2.Text=e.Y.ToString();
               
            }
            if (MouseButtons.Left == e.Button)
            {

                //si no hay modo grafico, no hay puntero, en modo texto se llama cursor
                //cada vez q se mueva el mouse yo quiero que se dibuje uncirculo
                //cuando se mueva puede dibujar un circulo lleno o uno vacio
                if (opcion == 1)
                {
                    canva.DrawEllipse(lapiz, e.X, e.Y, 40, 40);
                    canvaGuardar.DrawEllipse(lapiz, e.X, e.Y, 40, 40);
                    //e es un parametro del evento, me da los parametros de donde está el puntero en x y en y, el 60 es el ancho del circulo y la altura
                }
                //circulo lleno
                if (opcion == 2)
                {
                    //para reforzar lo de rgb 
                    brocha.Color = Color.FromArgb(aleatorio.Next(255), aleatorio.Next(255), aleatorio.Next(255));
                    canva.FillEllipse(brocha, e.X, e.Y, 40, 40);
                    canvaGuardar.FillEllipse(brocha, e.X, e.Y, 40, 40);
                }
                if (opcion == 3)
                {
                    //dibujar con lineas
                    //las lineas se pintan con lapiz no con brocha
                    lapiz.Color = Color.FromArgb(aleatorio.Next(255), aleatorio.Next(255), aleatorio.Next(255));
                    canva.DrawLine(lapiz, punto1.X, punto1.Y, e.X, e.Y);
                    canvaGuardar.DrawLine(lapiz, punto1.X, punto1.Y, e.X, e.Y);
                }
                if (opcion == 5)
                {
                    //borrador 
                    brocha.Color = this.BackColor;
                    canva.FillEllipse(brocha, e.X, e.Y, 40, 40);
                    canvaGuardar.FillEllipse(brocha, e.X, e.Y, 40, 40);
                }
               
            }

        }

        private void toolStripButton5_Click(object sender, EventArgs e)
        {
            //es circulo vacio
            opcion = 1;
        }

        private void toolStripButton4_Click(object sender, EventArgs e)
        {
            opcion = 2;

        }

        private void siluetaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            opcion = 2;
        }

        private void rellenoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            opcion = 1;
        }

        private void toolStripButton6_Click(object sender, EventArgs e)
        {
            colorDialog1.ShowDialog();//abre o muestra la ventana de la paleta de colores
            brocha.Color = colorDialog1.Color;
            lapiz.Color = colorDialog1.Color;
        }

        private void cambiarColorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            colorDialog1.ShowDialog();
            brocha.Color = colorDialog1.Color;
            lapiz.Color = colorDialog1.Color;
        }

        private void guardarArchivoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            saveFileDialog1.Filter = "Archivo JPG|*.JPG|Archivo PNG|*.PNG|Archivo de texto|*.TXT";
            saveFileDialog1.ShowDialog(this);//siempre que hay parentesis: funcion o metodo
            imagen.Save(saveFileDialog1.FileName, System.Drawing.Imaging.ImageFormat.Jpeg);
            MessageBox.Show("El archivo se guardó en: " + saveFileDialog1.FileName.ToString(), "Información de guardar", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void abrirArchivoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Archivo JPG|*.JPG|Archivo PNG|*.PNG|Archivo de texto|*.TXT";
            openFileDialog1.ShowDialog();
        }

        private void salirToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void cambiarColorToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            colorDialog1.ShowDialog();
            brocha.Color = colorDialog1.Color;
            lapiz.Color = colorDialog1.Color;
        }

        private void toolStripButton7_Click(object sender, EventArgs e)
        {
            //printDialog1.ShowDialog(this);
            documento.PrintPage += (s, ev) =>
            {
                if (imagen != null)
                {
                    ev.Graphics.DrawImage(imagen, new Point(0, 0));
                }
            };

            if (printDialog1.ShowDialog(this) == DialogResult.OK)
            {
                documento.Print();
            }
        }

        private void imprirmirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            documento.PrintPage += (s, ev) =>
            {
                if (imagen != null)
                {
                    ev.Graphics.DrawImage(imagen, new Point(0, 0));
                }
            };

            if (printDialog1.ShowDialog(this) == DialogResult.OK)
            {
                documento.Print();
            }
        }

        private void imprimirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            documento.PrintPage += (s, ev) =>
            {
                if (imagen != null)
                {
                    ev.Graphics.DrawImage(imagen, new Point(0, 0));
                }
            };

            if (printDialog1.ShowDialog(this) == DialogResult.OK)
            {
                documento.Print();
            }
        }

        private void toolStripButton9_Click(object sender, EventArgs e)
        {
            opcion = 3;
        }

        private void abanicoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            opcion = 3;
        }

        private void Form1_MouseClick(object sender, MouseEventArgs e)
        {
            if (opcion == 6)
            {
                //guardar los puntos en arreglo tipo puntos
                //para despues dibujar la figura
                //metemos datos a combobox y listbox
                //ambos son arreglos en su interior
                listBox1.Items.Add(e.X.ToString()+','+ e.Y.ToString());
                //listbox ocupa mas espacio
                //comboBox1.Items.Add(e.X.ToString() + ',' + e.Y.ToString());
                //es desplegable
                //por afuera son diferentes pero por dentro son iguales
                //Array.Resize(ref mispuntos,conta++);
                //mispuntos[conta - 1].X = e.X;
                //mispuntos[conta - 1].X = e.Y;
            }

            //para que se guarden las coordenadas donde di clic
            //guardar la posicion del clic :P en opcion=3
            if (opcion == 3)
            {
                //el clic es para el abanico 
                punto1.X = e.X;
                punto1.Y = e.Y;
            }
        }

        private void limpiarPantallaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            canva.Clear(Color.White);//se ve pero no se guarda
            canvaGuardar.Clear(Color.White);//se guarda pero no se ve
                                            ////ocultar objetos visuales
            groupBox1.Visible = false;
            groupBox2.Visible = false;
            groupBox3.Visible = false;
            button1.Visible = false;
            //button2.Visible= false;
        }

        private void toolStripButton10_Click(object sender, EventArgs e)
        {
            //prueba
            //hacer mas ancho el lapiz
            //lapiz.Width = 10;
            //lapiz.Color = Color.PaleVioletRed;
            //canva.DrawEllipse(lapiz,200,300,300,100);
            //dibujar una elipse
            //canvaGuardar.DrawEllipse(lapiz, 200, 300, 300, 100);
            //cambiar color brocha
            //brocha.Color = Color.Aquamarine;
            //elipse llena 
            //canva.FillEllipse(brocha, 600, 500, 400, 200);
            //x,y,w,h
            //canvaGuardar.FillEllipse(brocha, 600, 500, 400, 200);

            ///linea
            /////cambiar color y ancho del lapiz para dibujar las lineas
            //lapiz.Color = Color.ForestGreen;
            //lapiz.Width = 2;
            //canva.DrawLine(lapiz, 200, 300, 600, 500);
            //canvaGuardar.DrawLine(lapiz, 200, 300, 600, 500);
            //canva.DrawLine(lapiz, 200+300, 300, 600+400, 500);
            //canvaGuardar.DrawLine(lapiz, 200 + 300, 300, 600 + 400, 500);
            //rectangulo
            //canva.DrawRectangle(lapiz, 200, 300, 300, 100);
            //canvaGuardar.DrawRectangle(lapiz, 200, 300, 300, 100);
            //canva.DrawRectangle(lapiz, 600, 500, 400, 200);
            //canvaGuardar.DrawRectangle(lapiz, 600, 500, 400, 200);

            //TAREA:
            brocha.Color = Color.SaddleBrown;
            canva.FillEllipse(brocha, 80, 80, 300, 200);
            //rayas verticales
            lapiz.Color = Color.DarkGoldenrod;
            lapiz.Width = 18;
            canva.DrawLine(lapiz, 120, 109, 120, 253);
            canva.DrawLine(lapiz, 342, 109, 342, 253);
            lapiz.Width = 12;
            canva.DrawLine(lapiz, 144, 160, 144, 200);
            canva.DrawLine(lapiz, 168, 160, 168, 200);
            canva.DrawLine(lapiz, 192, 160, 192, 200);
            canva.DrawLine(lapiz, 216, 160, 216, 200);
            canva.DrawLine(lapiz, 240, 160, 240, 200);
            canva.DrawLine(lapiz, 264, 160, 264, 200);
            canva.DrawLine(lapiz, 288, 160, 288, 200);
            canva.DrawLine(lapiz, 312, 160, 312, 200);


            //raya horizonal
            lapiz.Width = 5;
            canva.DrawLine(lapiz, 125, 180, 335, 180);
            //al rededor café
            lapiz.Color = Color.SaddleBrown;
            lapiz.Width = 5;
            canva.DrawEllipse(lapiz, 80, 80, 300, 200);
            //al rededor blanca
            lapiz.Color = this.BackColor;
            lapiz.Width = 8;
            canva.DrawEllipse(lapiz, 75, 75, 315, 210);

            ///HUEVO
            brocha.Color = Color.Bisque;
            canva.FillEllipse(brocha, 450, 80, 180, 250);
            brocha.Color = Color.Gold;
            canva.FillEllipse(brocha, 490, 180, 100, 100);
            //ESPEJO
            //espejo azul
            brocha.Color = Color.LightSkyBlue;
            canva.FillEllipse(brocha, 100, 400, 100, 140);
            //rayas blancas
            lapiz.Color = Color.White;
            lapiz.Width = 13;
            canva.DrawLine(lapiz, 120, 410, 200, 490);
            lapiz.Width = 5;
            canva.DrawLine(lapiz, 110, 430, 200, 520);
            //palo base rosa
            lapiz.Width = 10;
            lapiz.Color = Color.DeepPink;
            canva.DrawLine(lapiz, 150, 545, 150, 580);
            //base rosa
            lapiz.Width = 10;
            lapiz.Color = Color.Fuchsia;
            canva.DrawEllipse(lapiz, 120, 580, 60, 5);
            //marco rosa
            lapiz.Width = 15;
            canva.DrawEllipse(lapiz, 97, 400, 105, 141);


            //REMOLINO 
            brocha.Color = Color.Black;
            canva.FillRectangle(brocha, 810, 90, 410, 300);
            lapiz.Width = 2;
            lapiz.Color = Color.White;
            // canva.DrawEllipse(lapiz, 820, 140, 380, 90);
            //canva.DrawEllipse(lapiz, 835, 150, 355, 90);
            //canva.DrawEllipse(lapiz, 850, 160, 330, 90);
            //canva.DrawEllipse(lapiz, 862, 170, 310, 90);//
            //canva.DrawEllipse(lapiz, 875, 180, 285, 90);
            //canva.DrawEllipse(lapiz, 890, 190, 265, 90);
            //canva.DrawEllipse(lapiz, 900, 200, 245, 90);

            //canva.DrawEllipse(lapiz, 920, 235, 200, 60);//

            ////
            ///

            canva.DrawEllipse(lapiz, 875, 190, 290, 30);
            canva.DrawEllipse(lapiz, 885, 200, 270, 30);
            canva.DrawEllipse(lapiz, 895, 210, 250, 30);
            canva.DrawEllipse(lapiz, 905, 220, 230, 30);
            canva.DrawEllipse(lapiz, 915, 230, 210, 30);
            canva.DrawEllipse(lapiz, 925, 240, 190, 30);
            canva.DrawEllipse(lapiz, 935, 250, 170, 30);
            canva.DrawEllipse(lapiz, 945, 260, 150, 30);
            ///

            canva.DrawEllipse(lapiz, 955, 270, 130, 30);
            canva.DrawEllipse(lapiz, 965, 280, 110, 30);
            canva.DrawEllipse(lapiz, 975, 290, 90, 30);
            canva.DrawEllipse(lapiz, 985, 300, 70, 30);
            canva.DrawEllipse(lapiz, 995, 315, 50, 30);
            canva.DrawEllipse(lapiz, 1005, 330, 30, 30);



        }

        private void toolStripButton11_Click(object sender, EventArgs e)
        {
            groupBox1.Visible = true;
            groupBox2.Visible = true;
            //boton de triangulo
            opcion = 4;
            //dibujara el triangulo
            //dibujar los ejes cartesianos
            //crear dos variables enteras
            int xW = this.Width / 2; //mitad pantalla en x
            int yH = this.Height / 2;
            lapiz.Width = 5;
            //lapiz.Color = Color.Black;



            //vamos a ahcer un for por cada ciclo
            lapiz.Width = 1;
            lapiz2.Width = 1;
            lapiz3.Width = 1;
            lapiz4.Width = 1;
            // lapiz.Color = Color.HotPink;

            for (int y1 = 0; y1 < yH; y1 += 10)
            {
                canva.DrawLine(lapiz, xW, y1, xW + y1, yH);
                canvaGuardar.DrawLine(lapiz, xW, y1, xW + y1, yH);

                //izquierda arriba
                // canva.DrawLine(lapiz, xW, y1, xW - y1, yH);
                //abajo 
                // canva.DrawLine(lapiz, y1, yH, xW+y1,yH+y1);
                //canva.DrawLine(lapiz, xW, this.Height - y1, xW - y1, yH);
                //abajo derecha
                // canva.DrawLine(lapiz, xW, this.Height - y1, xW+y1, yH);

            }
            // lapiz.Color = Color.LimeGreen;
            for (int y1 = 0; y1 < yH; y1 += 10)
            {
                canva.DrawLine(lapiz2, xW, y1, xW - y1, yH);
                canvaGuardar.DrawLine(lapiz2, xW, y1, xW - y1, yH);

            }
            // lapiz.Color = Color.HotPink;
            for (int y1 = 0; y1 < yH; y1 += 10)
            {
                canva.DrawLine(lapiz3, xW, this.Height - y1, xW - y1, yH);
                canvaGuardar.DrawLine(lapiz3, xW, this.Height - y1, xW - y1, yH);

            }
            //lapiz.Color = Color.LimeGreen;
            for (int y1 = 0; y1 < yH; y1 += 10)
            {
                canva.DrawLine(lapiz4, xW, this.Height - y1, xW + y1, yH);
                canvaGuardar.DrawLine(lapiz4, xW, this.Height - y1, xW + y1, yH);

            }
            //mostramos controles de modificacion  
            canva.DrawLine(lapiz5, xW, 0, xW, this.Height);
            canvaGuardar.DrawLine(lapiz5, xW, 0, xW, this.Height);
            canva.DrawLine(lapiz5, 0, yH, this.Width, yH);
            canvaGuardar.DrawLine(lapiz5, 0, yH, this.Width, yH);
        }

        private void limpiarPantallaToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            canva.Clear(Color.White);//se ve pero no se guarda
            canvaGuardar.Clear(Color.White);//se guarda pero no se ve 
            //button2.Visible=false;
            button1.Visible=false;
            groupBox1.Visible = false;
            groupBox3.Visible = false;
            groupBox2.Visible = false;
        }

        private void radioButton5_CheckedChanged(object sender, EventArgs e)
        {
            //radiobutton del color en el triangulo
            //llamar la ventana de colores para cambiar el cuadrante seleccionado 
            colorDialog1.ShowDialog();//abre o muestra la ventana de la paleta de colores
            //checamos cual cuadrante seleccionamos 
            if (radioButton1.Checked == true)
            {
                //cuadrante 1 
                lapiz.Color = colorDialog1.Color;
            }
            if (radioButton2.Checked == true)
            {
                //cuadrante 2
                lapiz2.Color = colorDialog1.Color;

            }
            if (radioButton3.Checked == true)
            {
                //cuadrante 3
                lapiz3.Color = colorDialog1.Color;

            }
            if (radioButton4.Checked == true)
            {
                //cuadrante 4
                lapiz4.Color = colorDialog1.Color;

            }
            //se repinta el triangulo completo 
            toolStripButton11_Click(this, e);
        }

        private void toolStripButton12_Click(object sender, EventArgs e)
        {
            lapiz.Color = Color.Black;
            groupBox3.Visible = true;
            button1.Visible = true;
            lapiz.Width = 5;

            canva.DrawLine(lapiz, 200, 215, 200, 415);
            canva.DrawLine(lapiz, 350, 215, 350, 415);
            canva.FillEllipse(brocha, 200, 400, 150, 30);
            lapiz.Color = Color.Black;
            canva.DrawEllipse(lapiz, 200, 200, 150, 30);
            //triangulo
            // canva.DrawLine(lapiz,450,400,350,600);
            //canva.DrawLine(lapiz, 450, 400, 550, 600);
            //canva.DrawLine(lapiz, 350, 600, 550, 600);
            canva.DrawPolygon(lapiz, new Point[] { new Point(450, 400), new Point(550, 600), new Point(350, 600) });
            canva.FillPolygon(brocha2, new Point[] { new Point(550, 300), new Point(650, 500), new Point(450, 500) });
            canva.DrawLine(lapiz, 450, 400, 550, 300);


            canva.DrawLine(lapiz, 550, 600, 650, 500);
            //lapiz.Color = Color.BlueViolet;
            canva.DrawLine(lapiz, 350, 600, 450, 500);

            //cuadrado
            //canva.DrawRectangle(lapiz,800,200,200,200);
            canva.FillRectangle(brocha3, 900, 200, 200, 200);
            lapiz.Color = Color.Black;
            canva.DrawLine(lapiz, 900, 200, 800, 300);
            canva.DrawLine(lapiz, 1100, 400, 1000, 500);
            canva.DrawLine(lapiz, 800, 500, 900, 400);
            canva.DrawLine(lapiz, 1000, 300, 1100, 200);
            //lapiz.Color = Color.GreenYellow;
            canva.DrawRectangle(lapiz, 800, 300, 200, 200);
            //canva.FillRectangle(brocha3,900,300,200,200);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            colorDialog1.ShowDialog();
            if (radioButton7.Checked == true)
            {
                brocha.Color = colorDialog1.Color;
            }
            if (radioButton8.Checked == true)
            {
                brocha2.Color = colorDialog1.Color;
            }
            if (radioButton9.Checked == true)
            {
                brocha3.Color = colorDialog1.Color;
            }
            toolStripButton12_Click(this, e);
        }

        private void toolStripButton13_Click(object sender, EventArgs e)
        {//dibujar personaje
           // button2.Visible = true;
            opcion = 6;
           
        }

        private void toolStripButton8_Click(object sender, EventArgs e)
        {
            //se pinta del mismo color del fondo 
            opcion = 5;
        }

        private void borradorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            opcion = 5;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            dibujar2Dpersonaje();
        }

        private void toolStripButton14_Click(object sender, EventArgs e)
        {
            lapiz.Color = Color.Black;
            // Cabeza 
            canva.DrawRectangle(lapiz, 490, 280, 60, 60);

            // Cuerpo 
            canva.DrawEllipse(lapiz, 505, 340, 30, 30);
            canva.DrawEllipse(lapiz, 505, 370, 30, 30);
            canva.DrawEllipse(lapiz, 505, 400, 30, 30);
            canva.DrawEllipse(lapiz, 505, 430, 30, 30);
            canva.DrawEllipse(lapiz, 505, 460, 30, 30);
            canva.DrawEllipse(lapiz, 505, 490, 30, 30);

            // Alas superiores
            canva.DrawEllipse(lapiz, 385, 320, 120, 100);   // ala izquierda superior
            canva.DrawEllipse(lapiz, 535, 320, 120, 100);   // ala derecha superior

            // Alas inferiores
            canva.DrawEllipse(lapiz, 385, 420, 120, 100);   // ala izquierda inferior
            canva.DrawEllipse(lapiz, 535, 420, 120, 100);   // ala derecha inferior

            // Antenas
            canva.DrawLine(lapiz, 490, 280, 445, 240);      // antena izquierda
            canva.DrawLine(lapiz, 540, 280, 585, 240);      // antena derecha
            canva.DrawEllipse(lapiz, 430, 235, 15, 15);     // punta izquierda
            canva.DrawEllipse(lapiz, 585, 235, 15, 15);     // punta derecha

        }

        private void cargarPuntosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //cargaremos los puntos del archivo de texto
            openFileDialog1.Filter = "Archivo JPG|*.JPG|Archivo PNG|*.PNG|Archivo de texto|*.TXT";
            openFileDialog1.ShowDialog();
            lector=new StreamReader(openFileDialog1.FileName);
            //limpiar la listbox
            listBox1.Items.Clear();
            listBox1.Visible = true;
           // comboBox1.Items.Clear();

            while (!lector.EndOfStream)
            {
                listBox1.Items.Add(lector.ReadLine());
            }
            lector.Close();
            MessageBox.Show("Los puntos ya están listos para dibujar", "INFORMACION",MessageBoxButtons.OK,MessageBoxIcon.Information);
        }

        private void dibujarPersonajeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            dibujar2Dpersonaje();
        }

        private void dibujar2Dpersonaje()
        {
            //dibujamos la figura en la que se guardaron los puntos
            //sacrlos de listbox y guardarlos en mis puntos
            int c_puntos = listBox1.Items.Count;
            mispuntos = new Point[c_puntos];
            for (int i = 0; i < c_puntos; i++)
            {//recorre todo el listbox y pasarlo a mis puntos
                int pos_coma = listBox1.Items[i].ToString().IndexOf(',');
                mispuntos[i].X = int.Parse(listBox1.Items[i].ToString().Substring(0, pos_coma));
                //substraer Y de la misma cadena
                mispuntos[i].Y = int.Parse(listBox1.Items[i].ToString().Substring(pos_coma + 1));
                //MessageBox.Show(mispuntos[i].X.ToString()+','+mispuntos[i].Y.ToString());
            }
            colorDialog1.ShowDialog();//abre o muestra la ventana de la paleta de colores
            brocha.Color = colorDialog1.Color;
           lapiz.Color = colorDialog1.Color;
            //dibujar el poligono
            //lapiz.Color = Color.Black;
            canva.DrawPolygon(lapiz, mispuntos);
            canvaGuardar.DrawPolygon(lapiz, mispuntos);
            //brocha.Color = Color.Black;
            canva.FillPolygon(brocha, mispuntos);
            canvaGuardar.FillPolygon(brocha, mispuntos);
        }

        private void cargarTodoToolStripMenuItem_Click(object sender, EventArgs e)
        {//se cargara todos los archivos 1x1 de manera estatica
            brocha.Color = Color.Black;
            lapiz.Color= Color.Black;
           lector = new StreamReader("C:\\Users\\52639\\OneDrive\\Documentos\\puntos\\puntosbudew 2.TXT");
            dibuja_parte();
            brocha.Color = Color.Pink;
           lector = new StreamReader("C:\\Users\\52639\\OneDrive\\Documentos\\puntos\\cosarosa1.TXT");
            dibuja_parte();
            brocha.Color = Color.Pink;
            lector = new StreamReader("C:\\Users\\52639\\OneDrive\\Documentos\\puntos\\pie_derecho_oficial.TXT");
            dibuja_parte();
            brocha.Color = Color.Pink;
            lector = new StreamReader("C:\\Users\\52639\\OneDrive\\Documentos\\puntos\\pie_izquierdo_oficial.TXT");
            dibuja_parte();
        }

        private void dibuja_parte()
        {
            listBox1.Items.Clear();

            while (!lector.EndOfStream)
            {
                listBox1.Items.Add(lector.ReadLine());
            }
            lector.Close();

            int c_puntos = listBox1.Items.Count;
            mispuntos = new Point[c_puntos];
            for (int i = 0; i < c_puntos; i++)
            {//recorre todo el listbox y pasarlo a mis puntos
                int pos_coma = listBox1.Items[i].ToString().IndexOf(',');
                mispuntos[i].X = int.Parse(listBox1.Items[i].ToString().Substring(0, pos_coma));
                //substraer Y de la misma cadena
                mispuntos[i].Y = int.Parse(listBox1.Items[i].ToString().Substring(pos_coma + 1));
                //MessageBox.Show(mispuntos[i].X.ToString()+','+mispuntos[i].Y.ToString());
            }
            //colorDialog1.ShowDialog();//abre o muestra la ventana de la paleta de colores
           // brocha.Color = colorDialog1.Color;
           // lapiz.Color = colorDialog1.Color;

            //dibujar el poligono
            //lapiz.Color = Color.Black;
            canva.DrawPolygon(lapiz, mispuntos);
            canvaGuardar.DrawPolygon(lapiz, mispuntos);
            //brocha.Color = Color.Black;
            canva.FillPolygon(brocha, mispuntos);
            canvaGuardar.FillPolygon(brocha, mispuntos);
        }
    }
}


