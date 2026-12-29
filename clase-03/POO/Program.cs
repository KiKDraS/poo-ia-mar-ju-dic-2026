namespace POO
{



    /*
        Conceptos POO
            -> El paradigma de programación orientada a objetos plantea que todo sistema o proceso informático puede modelarse con Objetos que se encuentren vivos en algún tipo de Ambiente y se relacionan con otros Objetos enviando y recibiendo Mensajes. Es decir, programar bajo este paradigma, implica que nuestros programas, deberán ser pensados sólo con objetos y mensajes.
            -> 4 Pilares
                -> Abstracción - Se utiliza para pensar qué capacidades debe tener una Clase
                -> Herencia
                -> Encapsulamiento
                -> Polimorfismo
            -> Clase - Modelo sobre el que se crean los Objetos  
                -> Atributos (variables)
                    -> Responden la pregunta ¿Qué tiene?
                -> Métodos (funciones)  
                    -> Responden la pregunta ¿Qué puede hacer?
                -> Son Tipo de Dato    
            -> Objeto - Instancia de una Clase (Copia de una Clase)
                -> new - Palabra reservada para indicar que se va a crear una instancia de clase    


    */


    /*
        Zona de Abstracción - Lugar dónde escribo las Clases
    */
    class Persona
    {
        /*
            Atributos (características)
        */
        int Dni = 123456789;
        string Nombre = "Pepe";

        /*
            Métodos (acciones)
        */
        public void Saludar()
        {
            Console.WriteLine($"Hola, me llamo {Nombre}");
        }
    }


    /*
        Para una institución privada, nos pidieron crear un programa que permita llevar un registro de alumnos inscriptos. Los alumnos podrán ser becados o pagar la cuota completa. Existen distintos niveles de beca. Debe almacenarse qué administrativo registro al alumno                        
    */


    /*
        Zona de Ejecución - Lugar dónde uso los Objetos
    */
    class Program
    {
        static void Main()
        {
            /*
            #region Conceptos básico de C#
            
                C# - Lenguaje de Programación Orientada a Objetos
                    -> Tiene tipado fuerte y estático
            
            // Variables
            string nombre = "Pepe";
            // nombre = 1;
            int entero = 1;
            double numDecimal = 2.5;

            // Funciones de Lenguaje
            Console.WriteLine("Esto se ve en la consola cuando ejecuta el programa");
            Console.WriteLine($"Ahora puedo usar una variable. Hola, {nombre}");

            // Listas
            List<string> nombres = new() { "Pepe", "Pepa", "Pepin" };
            nombres.ForEach(nombre => Console.WriteLine($"Hola, mi nombre es: {nombre}"));

            // Funciones
            void FuncionQueNoRetornaValor()
            {
                Console.WriteLine("Soy una función que no retorna valor");
            }

            FuncionQueNoRetornaValor(); // dotnet run - Ejecuta la función

            string FuncionQueRetornaDatoTipoString()
            {
                return "Esta función retorna un dato de tipo string";
            }

            string textoDeFuncion = FuncionQueRetornaDatoTipoString();
            Console.WriteLine(textoDeFuncion);

            #endregion
            */

            // Persona objPersona = new Persona();
            Persona objPersona = new();
            objPersona.Saludar();
        }
    }

}
