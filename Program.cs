using System;
using System.Threading;

namespace Test___Estilo_de_Aprendizaje___VAK
{
    class Program
    {
        private static bool c;
        static void Main(string[] args)
        {
            string?[,] item = 
            {{"¿Qué actividades disfruto más en mi tiempo libre?","En mi tiempo libre disfruto mas __________________"},
            {"Cuándo tratas de recordar algo ¿De qué manera lo haces?", "__________________________ suelo recordar las cosas"},
            {"¿A qué eventos te gusta asistir más?","Me gusta asistir ____________________________"},
            {"En tu tiempo libre, ¿Qué te gusta hacer?","__________________ lo hago en mi tiempo libre"},
            {"¿Qué prefieres?","Prefiero ______________________________ en mis vacaciones de fin de año"},
            {"¿Qué te puede atraer más de una persona?","________________________ me puede atraer más de una persona"},
            {"Si pudieras elegir en que triunfar más ¿Cuál elegirías?","Ser _______________________________ es algo en que quisiera triunfar"},
            {"¿Cuándo estás en clase que es lo que más te gusta?","En clases me gusta más __________________________________________"},
            {"Con que te indentificas más:","Con que te indentificas más: _________________________________"},
            {"Cuál sería tu idea en una cena romántica","Cuál sería tu idea en una cena romántica _______________________________"},
            {"Si te llegan a regalar un día completo en un lugar ¿cuál eligieras?","Si me llegan a regalar un día completo en un lugar elegería __________"},
            {"Cuando me mandan a hacer un mandado ¿Suelo recordarlo?","Cuando me mandan a hacer un mandado ¿Suelo recordarlo? _________________________________"},
            {"Cuando estás rodeado de amigos, ¿Qué haces?","Cuando estás rodeado de amigos, ¿Qué haces? _______________________________"},
            {"Cuando estas de viaje ¿Qué prefieres hacer?","Cuando estas de viaje ¿Qué prefieres hacer? _________________________________"},
            {"¿Qué consideras una buena distracción?","¿Qué consideras una buena distracción? ___________________________________________"},
            {"Ante una frase ¿Cómo lo escribes?","Ante una frase ¿Cómo lo escribes? ____________________________________________"},
            {"Cuando estoy con alguien tiendo a decir:","Cuando estoy con alguien tiendo a decir: ____________________________"},
            {"Eres una persona ....","Soy una persona _______________________________________________"},
            {"En tus tiempos libres ¿Qué prefieres hacer?","En tus tiempos libres ¿Qué prefieres hacer? _____________________"},
            {@"Si tienes una actividad que exponer en la Universidad 
    ¿Cómo la presentarías?","En la universidad presentaría una exposición _______________________________"},
            {"¿Qué es en lo primero que te fijas en una persona?","¿Qué es en lo primero que te fijas en una persona? ____________________"},
            {"En un ambiente deportivo ¿Qué te gustaría jugar?","En un ambiente deportivo ¿Qué te gustaría jugar? _________________________"},
            {"¿Cuándo me compro una computadora?","¿Cuándo me compro una computadora? ___________________________"},
            {"Cuando me encuentro con un amigo que tenía tiempo sin ver:","Cuando me encuentro con un amigo que tenía tiempo sin ver: ___________________________"},
            {"En una discusión lo que hago es:","En una discusión lo que hago es: ____________________________________"}};

            string?[,] opciones = new string[,] 

           {{"\n  Ver películas     ".PadRight(32,'-') + " A" , "ver películas"}, 
               {" Escuchar la radio ".PadRight(30,'-') + " B" , "escuchar la radio"},
               {" Bailar mucho      ".PadRight(30,'-') + " C" , "bailar mucho"},

            {"\n  A través de imágenes    ".PadRight(42,'-') + " A" , "a través de imágenes"},
               {" A través de sonidos     ".PadRight(40,'-') + " B" , "a través de sonidos"},
               {" A través de emociones   ".PadRight(40,'-') + " C" , "a través de emociones"},
           
            {"\n  A una exposición de arte ".PadRight(42,'-') + " A" , "a una exposición de arte"}, 
               {" A una coferencia         ".PadRight(40,'-') + " B" , "a una coferencia"},
               {" A un baile               ".PadRight(40,'-') + " C" , "a un baile"},
           
            {"\n  Ver series       ".PadRight(32,'-') + " A" , "ver series"}, 
               {" Escuchar música  ".PadRight(30,'-') + " B" , "escuchar música"},
               {" Leer algún libro ".PadRight(30,'-') + " C" , "leer algún libro"},
           
            {"\n  Ir a un museo            ".PadRight(42,'-') + " A" , "ir a un museo"}, 
               {" Ir a un concierto        ".PadRight(40,'-') + " B" , "ir a un concierto"},
               {" Participar en un maratón ".PadRight(40,'-') + " C" , "participar en un maratón"},
               
            {"\n  Su aspecto fisico        ".PadRight(42,'-') + " A" , "su aspecto fisico"}, 
               {" Sus conversaciones       ".PadRight(40,'-') + " B" , "sus conversaciones"},
               {" Su forma de ser y trato  ".PadRight(40,'-') + " C" , "su forma de ser y trato"},
               
            {"\n  Un gran pintor                 ".PadRight(42,'-') + " A" , "un gran pintor"}, 
               {" Un gran músico                 ".PadRight(40,'-') + " B" , "un gran músico"},
               {" Un gran mecánico de automoción ".PadRight(40,'-') + " C" , "un gran mecánico de automoción"},
               
            {"\n  Revisar el material   ".PadRight(45,'-') + " A \n" + 
              @"  en fisico y digital   ".PadRight(46,' '), "revisar el material en fisico y digital"}, 
            {"\n  Organicen debates o   ".PadRight(45,'-') + " B \n" + 
              @"  exposiciones          ".PadRight(46,' '), "organicen debates o exposiciones"},
            {"\n  Organicen actividades ".PadRight(45,'-') + " C \n" + 
              @"  para hacer cosas      ".PadRight(46,' ') , "organicen actividades para hacer cosas"},
               
            {"\n  Ser observador                    ".PadRight(47,'-') + " A" , "ser observador"}, 
               {" Por tener un tema de conversación ".PadRight(45,'-') + " B" , "por tener un tema de conversación"},
               {" Por tener una buena intuición     ".PadRight(45,'-') + " C" , "por tener una buena intuición"},
               
            {"\n  Que el lugar sea elegante ".PadRight(42,'-') + " A" , "que el lugar sea elegante"}, 
               {" Música romántica          ".PadRight(40,'-') + " B" , "música romántica"},
               {" Bailar tranquilamente     ".PadRight(40,'-') + " C" , "bailar tranquilamente"},
               
            {"\n  Un spa      ".PadRight(32,'-') + " A" , "un spa"}, 
               {" Un teatro ".PadRight(30,'-') + " B" , "un teatro"},
               {" Un museo  ".PadRight(30,'-') + " C" , "un museo"},
               
            {"\n  Memorizando las imágenes     ".PadRight(42,'-') + " A" , "memorizando las imágenes"}, 
               {" Lo repito hasta aprendérmelo ".PadRight(40,'-') + " B" , "lo repito hasta aprendérmelo"},
               {" Lo anoto en un papel         ".PadRight(40,'-') + " C" , "lo anoto en un papel"},
               
            {"\n  Observo su comportamiento         ".PadRight(47,'-') + " A" , "observo su comportamiento"}, 
               {" Escucho atentamente lo que dicen  ".PadRight(45,'-') + " B" , "escucho atentamente lo que dicen"},
               {" Imito sus movimientos.            ".PadRight(45,'-') + " C" , "imito sus movimientos"},
               
            {"\n  Admiro el paisaje                ".PadRight(47,'-') + " A" , "admiro el paisaje"}, 
               {" Escuchar música durante el viaje ".PadRight(45,'-') + " B" , "escuchar música durante el viaje"},
               {" Caminar por los alrededores      ".PadRight(45,'-') + " C" , "caminar por los alrededores"},
               /**/
            {"\n  Viendo un video          ".PadRight(45,'-') + " A" , "viendo un video"}, 
            {"\n  Las personas a tu        ".PadRight(45,'-') + " B \n" + 
              @"  alrededor hablan mucho   ".PadRight(46,' ') , "las personas a tu alrededor hablan mucho"},
            {"\n  estas aburrido y quieres ".PadRight(45,'-') + " C \n" + 
              @"  ponerte en movimiento    ".PadRight(46,' ') , "estas aburrido y quieres ponerte en movimiento"},
               
            {"\n  Ve las palabras antes  ".PadRight(45,'-') + " A \n" + 
              @"  de escribirlas         ".PadRight(46,' ') , "ve las palabras antes de escribirlas"}, 
            {"\n  Escribe las palabras   ".PadRight(45,'-') + " B \n" + 
              @"  según lo que escuchas  ".PadRight(46,' '), "escribe las palabras según lo que escuchas"},
            {"\n  Escribe las palabras y ".PadRight(46,'-') + " C \n" + 
              @"  las comprueba si dan 
  buena ""espina""       ".PadRight(71,' '), "escribe las palabras y las comprueba si dan buena \"espina\""},
               
            {"\n  Veo lo que quieres decir ".PadRight(42,'-') + " A" , "veo lo que quieres decir"}, 
               {" Escucho lo que dices     ".PadRight(40,'-') + " B" , "escucho lo que dices"},
               {" Sé cómo se siente        ".PadRight(40,'-') + " C" , "sé cómo se siente"},
               
            {"\n  Capaz de memorizar información ".PadRight(45,'-') + " A \n" + 
              @"  usando imágenes                ".PadRight(46,' ') , "capaz de memorizar información usando imágenes"}, 
            {"\n  Capaz de memorizar información ".PadRight(45,'-') + " B \n" + 
              @"  escuchando audio               ".PadRight(46,' ') , "capaz de memorizar información escuchando audio"},
            {"\n  Poner en práctica lo aprendido ".PadRight(45,'-') + " C" , "poner en práctica lo aprendido"},
               
            {"\n  Ver memes         ".PadRight(32,'-') + " A" , "ver memes"}, 
               {" Escuchar Spotify  ".PadRight(30,'-') + " B" , "escuchar spotify"},
               {" Dibujar           ".PadRight(30,'-') + " C" , "dibujar"},
               
            {"\n  A través de imágenes o diseños ".PadRight(42,'-') + " A" , "a través de imágenes o diseños"}, 
               {" A través de audio o música     ".PadRight(40,'-') + " B" , "a través de audio o música"},
               {" A través de movimientos        ".PadRight(40,'-') + " C" , "a través de movimientos"},
               
            {"\n  Su forma de vestir ".PadRight(32,'-') + " A" , "su forma de vestir"}, 
               {" Su voz             ".PadRight(30,'-') + " B" , "su voz"},
               {" Su agilidad        ".PadRight(30,'-') + " C" , "su agilidad"},
               
            {"\n  Ajedrez           ".PadRight(32,'-') + " A" , "ajedrez"}, 
               {" Stop              ".PadRight(30,'-') + " B" , "stop"},
               {" Pelea de pulgares ".PadRight(30,'-') + " C" , "pelea de pulgares"},
               
            {"\n  Leo las instrucciones     ".PadRight(45,'-') + " A" , "leo las instrucciones"}, 
            {"\n  Escucho la explicación de ".PadRight(45,'-') + " B \n" + 
              @"  alquien antes de usarlo   ".PadRight(46,' ') , "escucho la explicación de alguien antes de usarlo"},
            {"\n  Me adelanto y aprendo     ".PadRight(45,'-') + " C \n" + 
              @"  mientras lo uso           ".PadRight(46,' ') , "me adelanto y aprendo mientras lo uso"},
               
            {"\n  Digo “Es bueno verte”                ".PadRight(47,'-') + " A" , "digo \"es bueno verte\""}, 
               {" Digo “Es genial escucharte de nuevo” ".PadRight(45,'-') + " B" , "digo \"es genial escucharte de nuevo\""},
               {" Les doy un apretón de mano           ".PadRight(45,'-') + " C" , "les doy un apretón de mano"},
               
            {"\n  Ser simplemente espectador        ".PadRight(47,'-') + " A" , "ser simplemente espectador"}, 
               {" Escuchar atentamente sus palabras ".PadRight(45,'-') + " B" , "escuchar atentamente sus palabras"},
               {" Intervenir                        ".PadRight(45,'-') + " C" , "intervenir"}};

            string?[] respuestaS = new string[item.Length];
            int[,] respuestaC = new int[opciones.Length, 1];

            //[0] = Visual, [1] = Auditivo, [2] Kinéstésico;
            int[] Suma = new int[3] { 0, 0, 0 };

            string unanManagua = @"

           ██╗   ██╗    ███╗   ██╗     █████╗     ███╗   ██╗    
           ██║   ██║    ████╗  ██║    ██╔══██╗    ████╗  ██║    
           ██║   ██║    ██╔██╗ ██║    ███████║    ██╔██╗ ██║    
           ██║   ██║    ██║╚██╗██║    ██╔══██║    ██║╚██╗██║    
           ╚██████╔╝    ██║ ╚████║    ██║  ██║    ██║ ╚████║    
            ╚═════╝     ╚═╝  ╚═══╝    ╚═╝  ╚═╝    ╚═╝  ╚═══╝  
              __  __                                     
             |  \/  | __ _  _ _   __ _  __ _  _  _  __ _ 
             | |\/| |/ _` || ' \ / _` |/ _` || || |/ _` |
             |_|  |_|\__,_||_||_|\__,_|\__, | \_,_|\__,_|
                                        |___/              
";

            Animación.parpadeo(unanManagua, 3);
            Animación.PresioneEnter();

            Animación.Typing(@"          Este test esta diseñado para identificar tus estilos
          de aprendizaje según el modelo VAK


          Lea detenidamente las siguientes intrucciones:" + "\n"
, 50);

            Animación.PresioneColor();

            Console.Clear();
            Console.WriteLine(unanManagua);
            Animación.PresioneEnter();

            Animación.Typing(@"          El test esta enfocado en el modelo de Blander y Grinder
          que se centra en 3 canales de aprendizaje: Visual,
          Auditivo y Kinestésico, basado en la programación
          Neurolingüística que nos facilita la comprensión 
          de las vias preferentes de entrada, procesamiento y 
          salida de la información.

", 50);

            Animación.PresioneColor();

            Console.Clear();
            Console.WriteLine(unanManagua);
            Animación.PresioneEnter();

            Animación.Typing(@"          Tenga en cuenta lo siguiente a la hora de realizar su test:
    
        1. no existen respuestas correctas ni incorrectas.
           Por favor, responda usted verdaderamente cada
           cada pregunta. Seleccionar cada respuesta, según
           lo que piense que sea la respuesta correcta en 
           cada uno de los enunciados e valoraciones del
           cuestionario.

        2. El inventario cuenta con diferentes formas para
           su elaboración y estas son: Selección única,
           Selección Múltiple y Complete, usted deberá 
           elegir la forma de elaboración que desee. 
", 50);
            
            Animación.PresioneColor();

            int t = 0, r = 0, p = 0, top = 17, i = 0, opc = 0;
            string? prueba = "";

            /*try
            {*/

            do
            {
                // Menú
                do
                {
                    Console.Clear();
                    Console.WriteLine(unanManagua);
                    Console.WriteLine("\n\t\t  Menú \n");
                    Console.WriteLine("\n\t 1. Selección Unica");
                    Console.WriteLine("\n\t 2. Selección Múltiple");
                    Console.WriteLine("\n\t 3. Complete");
                    Console.WriteLine("\n\t 4. Salir");

                    Console.SetCursorPosition(40, 19);
                    Console.Write("(        )");

                    Console.SetCursorPosition(44, 19);
                    prueba = Console.ReadLine();

                    opc = 0;

                    if (prueba != "1" && prueba != "2" && prueba != "3" && prueba != "4")
                    {
                        Console.SetCursorPosition(40, 25);
                        Console.WriteLine("\n\tEl dato que ingreso no es valido");
                        Animación.PresioneColor();
                        continue;
                    }

                    opc = Convert.ToInt32(prueba);
                    if (opc == 4)
                        break;

                    t = 0; r = 0; p = 0; top = 17; i = 0;
                    Suma[0] = 0; Suma[1] = 0; Suma[2] = 0;

                } while (opc != 1 && opc != 2 && opc != 3);

                switch (opc)
                {
                    case 1:

                        r = 1;
                        for (i = 0; i < 25; i++)
                        {
                            do
                            {

                                //Item selección única

                                Console.Clear();
                                Console.WriteLine(unanManagua);

                                Animación.PresioneColor("Responda \"A\", \"B\" o \"C\" según considere correcto \n", false);
                                Console.WriteLine("\n " + (i + 1) + " " + item[i, 0]);

                                do
                                {
                                    Console.Write(" " + opciones[t, 0]);
                                    Console.WriteLine();
                                    t += 1;
                                    p++;
                                } while (p <= 2);

                                Console.SetCursorPosition(50, 21);
                                Console.Write("(        )");

                                Console.SetCursorPosition(54, 21);
                                respuestaS[i] = Console.ReadLine().ToUpper()
                                ;

                                if (respuestaS[i] != "A" && respuestaS[i] != "B" && respuestaS[i] != "C" && respuestaS[i] != null)
                                {
                                    if (i == 7 || i == 14 || i == 15 || i == 17 || i == 22)
                                    {
                                        Console.SetCursorPosition(2,27);
                                        Console.WriteLine();
                                        Console.WriteLine("\n\n\tEl dato que usted ingreso no es valido");
                                        Animación.PresioneColor();
                                    }
                                    else
                                    {
                                        Console.WriteLine();
                                        Console.WriteLine("\n\n\tEl dato que usted ingreso no es valido");
                                        Animación.PresioneColor();
                                    }

                                    t -= 3; p = 0; r = 1;
                                    continue;
                                }

                                if (i == 7 || i == 14 || i == 15 || i == 17 || i == 22)
                                {
                                    Console.SetCursorPosition(2, 27);
                                    Console.WriteLine("\n\n\n\tUsted ingreso " + respuestaS[i]);
                                    Animación.PresioneColor();
                                }
                                else
                                {
                                    Console.WriteLine("\n\n\n\tUsted ingreso " + respuestaS[i]);
                                    Animación.PresioneColor();
                                }

                                if (respuestaS[i] == "A")
                                    Suma[0] += 5;
                                else if (respuestaS[i] == "B")
                                    Suma[1] += 5;
                                else if (respuestaS[i] == "C")
                                    Suma[2] += 5;

                                p = 0;
                            } while (respuestaS[i] != "A" && respuestaS[i] != "B" && respuestaS[i] != "C" && respuestaS[i] != null);
                        }

                        Console.Clear();
                        Console.WriteLine(unanManagua);

                        //Aqui inicia el modulo de los resultados del test

                        Console.WriteLine("\n\t  El test ha terminado, vea sus resultados:");
                        Console.WriteLine(" ");
                        Console.WriteLine("\t  ____________________________________________");
                        Console.WriteLine("\t | Pregunta | Auditivo | Visual | Kinéstesico |");
                        Console.WriteLine("\t |──────────┼──────────┼────────┼─────────────|");

                        for (int j = 0; j < 25; j++)
                        {
                            if (respuestaS[j] == "A")
                            {
                                if (Convert.ToString(j).Length == 2 || j == 9)
                                {
                                    Console.WriteLine("\t |    {0}    |    5     |        |             |", j + 1);
                                    Console.WriteLine("\t |──────────┼──────────┼────────┼─────────────|");
                                }
                                else
                                {
                                    Console.WriteLine("\t |     {0}    |     5    |        |             |", j + 1);
                                    Console.WriteLine("\t |──────────┼──────────┼────────┼─────────────|");
                                }

                            }
                            else if (respuestaS[j] == "B")
                            {
                                if (Convert.ToString(j).Length == 2 || j == 9 )
                                {
                                    Console.WriteLine("\t |    {0}    |          |    4   |             |", j + 1);
                                    Console.WriteLine("\t |──────────┼──────────┼────────┼─────────────|");
                                }
                                else
                                {
                                    Console.WriteLine("\t |     {0}    |          |    4   |             |", j + 1);
                                    Console.WriteLine("\t |──────────┼──────────┼────────┼─────────────|");
                                }
                            }
                            else
                            {
                                if (Convert.ToString(j).Length == 2 || j == 9)
                                {
                                    Console.WriteLine("\t |    {0}    |          |        |       4     |", j + 1);
                                    Console.WriteLine("\t |──────────┼──────────┼────────┼─────────────|");
                                }
                                else
                                {
                                    Console.WriteLine("\t |     {0}    |          |        |       4     |", j + 1);
                                    Console.WriteLine("\t |──────────┼──────────┼────────┼─────────────|");
                                }
                                
                            }
                        }

                        Console.WriteLine("\t |   TOTAL  |    {0}    |   {1}   |     {2}      |", Suma[0], Suma[1], Suma[2]);
                        Console.WriteLine("\t  ---------------------------------------------");

                        break;
                    case 2:

                        //Intrucción
                        Console.Clear();
                        Console.WriteLine(unanManagua);
                        Animación.PresioneEnter();

                        Animación.Typing(@"          Puedes escoger entre los puntajes ""1"", ""2"" o ""3"".
          En el espacio destinado para que ingrese su respuesta,
          Responda el número que mejor describa cómo se aplica
          cada declaración en usted. Responde honestamente, no 
          hay respuestas correctas o incorrectas"

, 50);
                        Console.WriteLine("\t\n                      _______________________________ ");
                        Console.WriteLine("\t             | Calificación de equivalencias |");
                        Console.WriteLine("\t             |                               |");
                        Console.WriteLine("\t             |   Puntaje      | Preferencias |");
                        Console.WriteLine("\t             |────────────────┼──────────────|");
                        Console.WriteLine("\t             |       1        |   Muy bajo   |");
                        Console.WriteLine("\t             |────────────────┼──────────────|");
                        Console.WriteLine("\t             |       2        |     Bajo     |");
                        Console.WriteLine("\t             |────────────────┼──────────────|");
                        Console.WriteLine("\t             |       3        |   Muy alto   |");
                        Console.WriteLine("\t              -------------------------------");

                        Animación.PresioneColor();
                        do
                        {
                            //Item selección múltiple
                            Console.Clear();
                            Console.WriteLine(unanManagua);

                            Animación.PresioneColor("Puedes escoger entre los puntajes \"1.\", \"2\" o \"3\" \n", false);
                            Console.WriteLine("\n" + (i + 1) + " " + item[i, 0]);
                            p = 0;

                            do
                            {
                                Console.Write(" " + opciones[t, 0]);
                                Console.Write(" (     ) \n");
                                t += 1; p++;

                            } while (p <= 2);

                            p = 0; top = 20; int left = 37;

                            do
                            {
                                if (i == 1 || i == 2 || i == 4 || i == 5 || i == 6 || i == 9 || i == 11 || i == 16)
                                    left = 47;

                                else if (i == 8 || i == 12 || i == 13 || i == 23 || i == 24)
                                    left = 52;

                                else if ( i == 19 )
                                {
                                    left = 47;

                                    if ( p == 0)
                                        top++;
                                }

                                else if (i == 7 || i == 14 || i == 15 || i == 17 || i == 22)
                                {
                                    left = 50;

                                    if ( i == 14 || i == 22)
                                    {
                                        if (p == 0)
                                            top = 20;
                                        else if (p == 1)
                                            top = 23;
                                        else
                                            top = 26;
                                    }

                                    else
                                    {
                                        if (p == 0)
                                            top = 21;
                                        else if (p == 1)
                                            top = 24;
                                        else
                                            if (i == 15)
                                                top = 28;
                                            else if (i == 17)
                                                top = 26;
                                            else
                                                top = 27;
                                    }
                                }

                                Console.SetCursorPosition(left, top);
                                respuestaS[p] = Console.ReadLine();

                                if (respuestaS[p] != "1" && respuestaS[p] != "2" && respuestaS[p] != "3")
                                {
                                       Console.SetCursorPosition(left - 2, top);
                                       Console.Write("     ");
                                       continue;
                                }

                                if (p != 0)
                                {
                                    if (respuestaS[p] == respuestaS[0])
                                    {
                                        Console.SetCursorPosition(left - 2, top);
                                        Console.Write("     ");
                                        continue;
                                    }

                                    if (p == 2)
                                    {
                                        if (respuestaS[p] == respuestaS[0])
                                        {
                                            Console.SetCursorPosition(left - 2, top);
                                            Console.Write("     ");
                                            continue;
                                        }
                                        else if (respuestaS[p] == respuestaS[1])
                                        {
                                            Console.SetCursorPosition(left - 2, top);
                                            Console.Write("     ");
                                            continue;
                                        }
                                    }

                                }

                                respuestaC[r, 0] = Convert.ToInt32(respuestaS[p]);
                                Suma[p] += respuestaC[r, 0];
                                p++; top++; r++;

                            } while (p <= 2);

                            i++;

                            Animación.PresioneColor();

                        } while (i < 25);

                        //Aqui inicia el modulo de los resultados del test

                        Console.Clear();
                        Console.WriteLine(unanManagua);
                        Console.WriteLine("\n\tEl test ha terminado, vea sus resultados:");
                        Console.WriteLine(" ");
                        Console.WriteLine("\t  ____________________________________________");
                        Console.WriteLine("\t | Pregunta | Auditivo | Visual | Kinéstesico |");
                        Console.WriteLine("\t |──────────┼──────────┼────────┼─────────────|");
                        Console.WriteLine("\t |    1     |    {0}     |    {1}   |      {2}      |", respuestaC[0, 0], respuestaC[1, 0], respuestaC[2, 0]);
                        Console.WriteLine("\t |──────────┼──────────┼────────┼─────────────|");

                        i = 1;

                        for (int j = 2; j < 74; j++)
                        {
                            if(Convert.ToString(i).Length == 2 || i == 9)
                            {
                                Console.WriteLine("\t |   {0}     |    {1}     |    {2}   |      {3}      |", i += 1, respuestaC[j += 1, 0], respuestaC[j += 1, 0], respuestaC[j + 1, 0]);
                                Console.WriteLine("\t |──────────┼──────────┼────────┼─────────────|");
                            }
                            else
                            {
                                Console.WriteLine("\t |    {0}     |    {1}     |    {2}   |      {3}      |", i += 1, respuestaC[j += 1, 0], respuestaC[j += 1, 0], respuestaC[j + 1, 0]);
                                Console.WriteLine("\t |──────────┼──────────┼────────┼─────────────|");
                            }                          
                        }

                        if (Convert.ToString(Suma[0]).Length == 1)
                            Console.Write("\t |  TOTAL   |    {0}     ", Suma[0]);

                        else
                            Console.Write("\t |  TOTAL   |   {0}     ", Suma[0]);

                        if (Convert.ToString(Suma[1]).Length == 1)
                            Console.Write("|    {0}   ", Suma[1]);

                        else
                            Console.Write("|   {0}   ", Suma[1]);

                        if (Convert.ToString(Suma[2]).Length == 1)
                            Console.Write("|      {0}      |", Suma[2]);

                        else
                            Console.Write("|     {0}      |", Suma[2]);

                        Console.WriteLine("\n\t  --------------------------------------------");

                        break;

                    case 3:

                        // item complete
                        for (i = 0; i < 25; i++)
                        {
                            Console.Clear();
                            Console.WriteLine(unanManagua);

                            Animación.PresioneColor("Completar el enunciado segun lo indique y considere correcto \n", false);
                            Console.WriteLine("\n" + (i + 1) + " " + item[i, 1]);

                            for (p = 0; p <= 2; p++)
                            {
                                Console.WriteLine(" " + opciones[t, 0]);
                                t += 1;
                            }

                            if (i == 0)
                                Console.SetCursorPosition(34, 18);
                            else if (i == 1)
                                Console.SetCursorPosition(2, 18);
                            else if (i == 2)
                                Console.SetCursorPosition(19, 18);
                            else if (i == 3)
                                Console.SetCursorPosition(2, 18);
                            else if (i == 4)
                                Console.SetCursorPosition(11, 18);
                            else if (i == 5)
                                Console.SetCursorPosition(2, 18);
                            else if (i == 6)
                                Console.SetCursorPosition(6, 18);
                            else if (i == 7)
                                Console.SetCursorPosition(25, 18);
                            else if (i == 8)
                                Console.SetCursorPosition(31, 18);
                            else if (i == 9)
                                Console.SetCursorPosition(44, 18);
                            else if (i == 10)
                                Console.SetCursorPosition(63, 18);
                            else if (i == 11)
                                Console.SetCursorPosition(58, 18);
                            else if (i == 12)
                                Console.SetCursorPosition(47, 18);
                            else if (i == 13)
                                Console.SetCursorPosition(47, 18);
                            else if (i == 14)
                                Console.SetCursorPosition(42, 18);
                            else if (i == 15)
                                Console.SetCursorPosition(37, 18);
                            else if (i == 16)
                                Console.SetCursorPosition(44, 18);
                            else if (i == 17)
                                Console.SetCursorPosition(19, 18);
                            else if (i == 18)
                                Console.SetCursorPosition(47, 18);
                            else if (i == 19)
                                Console.SetCursorPosition(48, 18);
                            else if (i == 20)
                                Console.SetCursorPosition(54, 18);
                            else if (i == 21)
                                Console.SetCursorPosition(52, 18);
                            else if (i == 22)
                                Console.SetCursorPosition(38, 18);
                            else if (i == 23)
                                Console.SetCursorPosition(62, 18);
                            else if (i == 24)
                                Console.SetCursorPosition(36, 18);

                            respuestaS[i] = Console.ReadLine().ToLower();

                            if (respuestaS[i] == opciones[t - 3, 1])
                                Suma[0] += 5;
                            else if (respuestaS[i] == opciones[t - 2, 1])
                                Suma[1] += 5;
                            else if (respuestaS[i] == opciones[t - 1, 1])
                                Suma[2] += 5;
                            else
                            {
                                if (i == 7 || i == 14 || i == 15 || i == 17 || i == 22)
                                {
                                    Console.SetCursorPosition(15, 31);
                                    Console.WriteLine("El dato que ingreso no es valido");
                                    Console.SetCursorPosition(15, 32);
                                    Animación.PresioneColor();
                                }
                                else if(i == 11 || i == 13 || i == 23)
                                {
                                    {
                                        Console.SetCursorPosition(15, 26);
                                        Console.WriteLine("El dato que ingreso no es valido");
                                        Console.SetCursorPosition(15, 27);
                                        Animación.PresioneColor();
                                    }
                                }
                                else
                                {
                                    Console.SetCursorPosition(15, 24);
                                    Console.WriteLine("El dato que ingreso no es valido");
                                    Console.SetCursorPosition(15, 25);
                                    Animación.PresioneColor();
                                }

                                t -= 3; i -= 1;

                            }
                        }

                        Console.Clear();
                        Console.WriteLine(unanManagua);

                        //Aqui inicia el modulo de los resultados del test

                        Console.WriteLine("\n\t  El test ha terminado, vea sus resultados:");
                        Console.WriteLine(" ");
                        Console.WriteLine("\t  __________________________________________________");
                        Console.WriteLine("\t | Pregunta  |  Auditivo  |  Visual  |  Kinéstesico |");
                        Console.WriteLine("\t |───────────┼────────────┼──────────┼──────────────|");

                        if (respuestaS[0] == opciones[0, 1])
                        {
                            Console.WriteLine("\t |     1     |     5      |          |              |");
                            Console.WriteLine("\t |───────────┼────────────┼──────────┼──────────────|");
                        }
                        else if (respuestaS[0] == opciones[1, 1])
                        {
                            Console.WriteLine("\t |     1     |            |    5     |              |");
                            Console.WriteLine("\t |───────────┼────────────┼──────────┼──────────────|");
                        }
                        else if (respuestaS[0] == opciones[2, 1])
                        {
                            Console.WriteLine("\t |     1     |            |          |       5       |");
                            Console.WriteLine("\t |───────────┼────────────┼──────────┼───────────────|");
                        }

                        p = 2;

                        for (i = 1; i < 24; i++)
                        {
                            if (respuestaS[i] == opciones[p + 1, 1])
                            {
                                if (Convert.ToString(i).Length == 2 || i == 9)
                                {
                                    Console.WriteLine("\t |    {0}     |     5      |          |              |", i + 1);
                                    Console.WriteLine("\t |───────────┼────────────┼──────────┼──────────────|");
                                }
                                else
                                {
                                    Console.WriteLine("\t |     {0}     |     5      |          |              |", i + 1);
                                    Console.WriteLine("\t |───────────┼────────────┼──────────┼──────────────|");
                                }
                                
                            }
                            else if (respuestaS[i] == opciones[p + 2, 1])
                            {
                                if (Convert.ToString(i).Length == 2 || i == 9)
                                {
                                    Console.WriteLine("\t |    {0}     |            |    5     |              |", i + 1);
                                    Console.WriteLine("\t |───────────┼────────────┼──────────┼──────────────|");
                                }
                                else
                                {
                                    Console.WriteLine("\t |     {0}     |            |    5     |              |", i + 1);
                                    Console.WriteLine("\t |───────────┼────────────┼──────────┼──────────────|");
                                }
                                
                            }

                            else if (respuestaS[i] == opciones[p + 3, 1])
                            {
                                if (Convert.ToString(i).Length == 2 || i == 9)
                                {
                                    Console.WriteLine("\t |    {0}     |            |          |      5       |", i + 1);
                                    Console.WriteLine("\t |───────────┼────────────┼──────────┼──────────────|");
                                }
                                else
                                {
                                    Console.WriteLine("\t |     {0}     |            |          |      5       |", i + 1);
                                    Console.WriteLine("\t |───────────┼────────────┼──────────┼──────────────|");
                                }                     
                            }

                            p = p + 3;
                        }

                        Console.WriteLine("\t |   TOTAL   |     {0}     |    {1}    |      {2}      |", Suma[0], Suma[1], Suma[2]);
                        Console.WriteLine("\t  --------------------------------------------------");

                        break;

                    case 4:

                        // Salir

                        Console.Clear();
                        Console.WriteLine(unanManagua);
                        Animación.PresioneEnter();

                        Animación.Typing(@"          ¡Muchas gracias por tomarte el tiempo para completar el test!

          Esta investigación es importante porque ayuda a 
          mejorar nuestra compresión de los estilos de 
          aprendizaje y queremos incentivar a investigar y 
          desarrollar sus estilos, combinándolos o perfeccionandolo.
          Si algún día no entienden algo en la forma en que les
          enseñaron sus docentes, busquen ustedes mismos su
          estilo para mejorar en aquellas areas donde se les
          dificulta su aprendizaje.

", 50);
                        Animación.PresioneColor("Presione una tecla para salir");
                        break;
                }

                if (opc == 4)
                    break;

                // Aqui inicia el proceso para encontrar el resultado del usuario.
                if(opc == 2)
                {
                    Console.WriteLine();
                    Console.WriteLine("\t      Visual      ".PadRight(35, '-') + (Suma[1] * 100 / 150) + "%");
                    Console.WriteLine("\t      Auditivo    ".PadRight(35, '-') + (Suma[0] * 100 / 150) + "%");
                    Console.WriteLine("\t      Kinestésico ".PadRight(35, '-') + (Suma[2] * 100 / 150) + "%");
                    Console.WriteLine();
                }
                else
                {
                    Console.WriteLine();
                    Console.WriteLine("\t      Visual      ".PadRight(35, '-') + (Suma[1] * 100 / 125) + "%");
                    Console.WriteLine("\t      Auditivo    ".PadRight(35, '-') + (Suma[0] * 100 / 125) + "%");
                    Console.WriteLine("\t      Kinestésico ".PadRight(35, '-') + (Suma[2] * 100 / 125) + "%");
                    Console.WriteLine();
                }
                

                if (Suma[0] > Suma[1])
                    if (Suma[0] > Suma[2])
                        Console.WriteLine("\t  Su estilo es auditivo");
                    else
                        if (Suma[0] == Suma[2])
                            Console.WriteLine("\t  Tiene dos estilos: auditivo y kinestésico");
                        else
                            Console.WriteLine("\t  Su estilo es Kinestésico");
                else
                    if (Suma[0] == Suma[1])
                        if (Suma[0] > Suma[2])
                            Console.WriteLine("\t  Tiene dos estilos: Auditivo y visual");
                        else
                            if (Suma[0] == Suma[2])
                                Console.WriteLine("\t  Tiene los estilos visual, auditivo y kinéstesico desarrollados");
                            else
                                Console.WriteLine("\t  Su estilo es Kinestésico");
                    else
                        if (Suma[1] > Suma[2])
                            Console.WriteLine("\t  su estilo es Visual");
                        else
                            if (Suma[1] == Suma[2])
                                Console.WriteLine("\t  Tiene dos estilos: visual y kinestésico");
                            else
                                Console.WriteLine("\t  Su estilo es kinestesico");

                Animación.PresioneColor();

            } while (opc != 4);

            /*}
            catch (Exception)
            {
                Console.Clear();
                Console.WriteLine(unanManagua);

                Animación.PresioneColor("Algo ha ocurrido mal, por favor intentelo de nuevo", false);
                Animación.PresioneColor();
            }*/
        }
    }
}