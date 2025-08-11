Public Class Datos
    Public Shared Alumnos As List(Of Alumno)

    Public Sub New()
        Alumnos = New List(Of Alumno)()
        ' Aquí puedes agregar alumnos de muestra
        Alumnos.Add(New Alumno(1, "Dimitri Mendeléiev", "RUSO", "INSTITUTO PEDAGÓGICO DE SAN PETERSBURGO",
                               New List(Of String) From {"Química, Física"},
                               New List(Of String) From {"Idiomas"},
                               My.Resources.Dmitri_Mendeléyev, "Dmitri_Mendeléyev", ""))

        Alumnos.Add(New Alumno(2, "Albert Einstein", "Aleman. Post. Suizo y Estadounidense", "Politécnico de Zúrich",
                                New List(Of String) From {"Física", "matemáticas"},
                                New List(Of String) From {"Idiomas y Biología"},
                                My.Resources.Albert_Einstein, "Albert_Einstein", "")) ' <--- AÑADIDO ID, RECURSO Y ""

        Alumnos.Add(New Alumno(3, "Isaac Newton", "Inglés", "Trinity College, Cambridge",
                                 New List(Of String) From {"Matemáticas", "Física"},
                                 New List(Of String) From {"Oratoria y Relaciones Personales"},
                                 My.Resources.Isaac_Newton, "Isaac_Newton", "")) ' <--- AÑADIDO ID, RECURSO Y ""

        Alumnos.Add(New Alumno(4, "Nikola tesla", "Serbio (Imperio Austrohúngaro), luego estadounidense", "Politécnico de Graz (incompleto)",
                                 New List(Of String) From {"Física", "mecánica"},
                                 New List(Of String) From {"Finanzas y relaciones comerciales"},
                                 My.Resources.Nikolas_Tesla, "Nikolas_Tesla", "")) ' <--- AÑADIDO ID, RECURSO Y ""

        Alumnos.Add(New Alumno(5, "Charles Darwin", "Británico", "Universidad de Cambridge",
                                 New List(Of String) From {"Biología", "Geologia"},
                                 New List(Of String) From {"Medicina (La abandono)"},
                                 My.Resources.Charles_Darwin, "Charles_Darwin", "")) ' <--- AÑADIDO ID, RECURSO Y ""

        Alumnos.Add(New Alumno(6, "Marie Curie", "Polaca, post. Francesa", "Universidad de París",
                                 New List(Of String) From {"Física", "Química"},
                                 New List(Of String) From {"Frances (al inicio)"},
                                 My.Resources.Marie_Curie, "Marie_Curie", "")) ' <--- AÑADIDO ID, RECURSO Y ""

        Alumnos.Add(New Alumno(7, "Alan Turing", "Británico", "Universidad de Cambridge",
                                 New List(Of String) From {"Matemáticas", "Lógica"},
                                 New List(Of String) From {"Habilidades sociales"},
                                 My.Resources.Alan_Turing, "Alan_Turing", "")) ' <--- AÑADIDO ID, RECURSO Y ""

        Alumnos.Add(New Alumno(8, "Stephen Hawking", "Británico", "Oxford y Cambridge",
                                 New List(Of String) From {"Física", "Cosmologia"},
                                 New List(Of String) From {"Desarrollo de la ELA (Esclerosis Lateral Amiotrófica alrededor de los 21Años"},
                                 My.Resources.Stephen_Hawking, "Stephen_Hawking", "")) ' <--- AÑADIDO ID, RECURSO Y ""

        Alumnos.Add(New Alumno(9, "Richard Feynman", "Estadounidense", "MIT y Princeton",
                                 New List(Of String) From {"Matemáticas", "Ciencias", "Electronica"},
                                 New List(Of String) From {"Escrtura Formal"},
                                 My.Resources.Richard_Feynman, "Richard_Feynman", "")) ' <--- AÑADIDO ID, RECURSO Y ""

        Alumnos.Add(New Alumno(10, "Robert Oppenheimer", "Estadounidense", "Harvard y Gotinga",
                                 New List(Of String) From {"Literatura", "Filosofía y Química"},
                                 New List(Of String) From {"Trabajo práctico y relaciones políticas"},
                                 My.Resources.Robert_Oppenheimer, "Robert_Oppenheimer", "")) ' <--- AÑADIDO ID, RECURSO Y ""

        Alumnos.Add(New Alumno(11, "Carl Sagan", "Estadounidense", "Universidad de Chicago",
                                 New List(Of String) From {"Ciencias", "comunicación"},
                                 New List(Of String) From {"Matemáticas puras"},
                                 My.Resources.Carl_Sagan, "Carl_Sagan", "")) ' <--- AÑADIDO ID, RECURSO Y ""

        Alumnos.Add(New Alumno(12, "Gregor Mendel", "Autriaco(Actual República Checa)", "Universidad de Viena",
                                 New List(Of String) From {"Biología", "estadística"},
                                 New List(Of String) From {"Examenes Estatales", "Física"},
                                 My.Resources.Gregor_Mendel, "Gregor_Mendel", "")) ' <--- AÑADIDO ID, RECURSO Y ""

        Alumnos.Add(New Alumno(13, "Werner Heisenberg", "Aleman", "Universidad de Múnich",
                                 New List(Of String) From {"Matemáticas avanzadas", "Física"},
                                 New List(Of String) From {"Política", "Diplomacia"},
                                 My.Resources.Werner_Heisenberg, "Werner_Heisenberg", "")) ' <--- AÑADIDO ID, RECURSO Y ""

        Alumnos.Add(New Alumno(14, "Niels Bohr", "Danés", "Universidad de Copenhague",
                                 New List(Of String) From {"Física", "Pensamiento Abstracto"},
                                 New List(Of String) From {"Expresion oral y escrita"},
                                 My.Resources.Niels_Bohr, "Niels_Bohr", "")) ' <--- AÑADIDO ID, RECURSO Y ""

        Alumnos.Add(New Alumno(15, "Enrico Fermi", "Italiano (naturalizado estadounidense)", "Universidad de Pisa",
                                 New List(Of String) From {"Física experimental y teórica", "Matemáticas"},
                                 New List(Of String) From {"Ética científica"},
                                 My.Resources.Enrico_Fermi, "Enrico_Fermi", "")) ' <--- AÑADIDO ID, RECURSO Y ""

        Alumnos.Add(New Alumno(16, "Georg Simon Ohm", "Alemán", "Universidad de Erlangen",
                                 New List(Of String) From {"Electrofísica", "Rigor experimental"},
                                 New List(Of String) From {"Reconocimiento", "Condiciones laborales precarias", "Rechazo Institucional"},
                                 My.Resources.Georg_Simon_Ohm, "Georg_Simon_Ohm", "")) ' <--- AÑADIDO ID, RECURSO Y ""

        Alumnos.Add(New Alumno(17, "Benjamín Franklin", "Estadounidense", "No asistio formalmente(Autodidacta)",
                                 New List(Of String) From {"Física", "filosofía natural"},
                                 New List(Of String) From {"Matemáticas Formal"},
                                 My.Resources.Benjamín_Franklin, "Benjamín_Franklin", "")) ' <--- AÑADIDO ID, RECURSO Y ""

        Alumnos.Add(New Alumno(18, "Galileo Galilei", "Italiano", "Universidad de Pisa",
                                 New List(Of String) From {"Matemáticas", "astronomía"},
                                 New List(Of String) From {"Filosofía aristotélica (criticada por él)"},
                                 My.Resources.Galileo_Galilei, "Galileo_Galilei", "")) ' <--- AÑADIDO ID, RECURSO Y ""

        'Alumnos.Add(New Alumno(2, "Albert Einstein", "Aleman. Post. Suizo y Estadounidense", "Politécnico de Zúrich",
        '                         New List(Of String) From {"Física", "matemáticas"},
        '                         New List(Of String) From {"Idiomas y Biología"},
        '                         My.Resources.Albert_Einstein, "Albert_Einstein"))

        'Alumnos.Add(New Alumno(3, "Isaac Newton", "Inglés", "Trinity College, Cambridge",
        '                         New List(Of String) From {"Matemáticas", "Física"},
        '                         New List(Of String) From {"Oratoria y Relaciones Personales"},
        '                         My.Resources.Isaac_Newton, "Isaac_Newton"))

        'Alumnos.Add(New Alumno(4, "Nikola tesla", "Serbio (Imperio Austrohúngaro), luego estadounidense", "Politécnico de Graz (incompleto)",
        '                         New List(Of String) From {"Física", "mecánica"},
        '                         New List(Of String) From {"Finanzas y relaciones comerciales"},
        '                         My.Resources.Nikolas_Tesla, "Nikolas_Tesla"))

        'Alumnos.Add(New Alumno(5, "Charles Darwin", "Británico", "Universidad de Cambridge",
        '                         New List(Of String) From {"Biología", "Geologia"},
        '                         New List(Of String) From {"Medicina (La abandono)"},
        '                         My.Resources.Charles_Darwin, "Charles_Darwin"))

        'Alumnos.Add(New Alumno(6, "Marie Curie", "Polaca, post. Francesa", "Universidad de París",
        '                         New List(Of String) From {"Física", "Química"},
        '                         New List(Of String) From {"Frances (al inicio)"},
        '                         My.Resources.Marie_Curie, "Marie_Curie"))

        'Alumnos.Add(New Alumno(7, "Alan Turing", "Británico", "Universidad de Cambridge",
        '                         New List(Of String) From {"Matemáticas", "Lógica"},
        '                         New List(Of String) From {"Habilidades sociales"},
        '                         My.Resources.Alan_Turing, "Alan_Turing"))

        'Alumnos.Add(New Alumno(8, "Stephen Hawking", "Británico", "Oxford y Cambridge",
        '                         New List(Of String) From {"Física", "Cosmologia"},
        '                         New List(Of String) From {"Desarrollo de la ELA (Esclerosis Lateral Amiotrófica alrededor de los 21Años"},
        '                         My.Resources.Stephen_Hawking, "Stephen_Hawking"))

        'Alumnos.Add(New Alumno(9, "Richard Feynman", "Estadounidense", "MIT y Princeton",
        '                         New List(Of String) From {"Matemáticas", "Ciencias", "Electronica"},
        '                         New List(Of String) From {"Escrtura Formal"},
        '                         My.Resources.Richard_Feynman, "Richard_Feynman"))

        'Alumnos.Add(New Alumno(10, "Robert Oppenheimer", "Estadounidense", "Harvard y Gotinga",
        '                         New List(Of String) From {"Literatura", "Filosofía y Química"},
        '                         New List(Of String) From {"Trabajo práctico y relaciones políticas"},
        '                         My.Resources.Robert_Oppenheimer, "Robert_Oppenheimer"))

        'Alumnos.Add(New Alumno(11, "Carl Sagan", "Estadounidense", "Universidad de Chicago",
        '                         New List(Of String) From {"Ciencias", "comunicación"},
        '                         New List(Of String) From {"Matemáticas puras"},
        '                         My.Resources.Carl_Sagan, "Carl_Sagan"))

        'Alumnos.Add(New Alumno(12, "Gregor Mendel", "Autriaco(Actual República Checa)", "Universidad de Viena",
        '                         New List(Of String) From {"Biología", "estadística"},
        '                         New List(Of String) From {"Examenes Estatales", "Física"},
        '                         My.Resources.Gregor_Mendel, "Gregor_Mendel"))

        'Alumnos.Add(New Alumno(13, "Werner Heisenberg", "Aleman", "Universidad de Múnich",
        '                         New List(Of String) From {"Matemáticas avanzadas", "Física"},
        '                         New List(Of String) From {"Política", "Diplomacia"},
        '                         My.Resources.Werner_Heisenberg, "Werner_Heisenberg"))

        'Alumnos.Add(New Alumno(14, "Niels Bohr", "Danés", "Universidad de Copenhague",
        '                         New List(Of String) From {"Física", "Pensamiento Abstracto"},
        '                         New List(Of String) From {"Expresion oral y escrita"},
        '                         My.Resources.Niels_Bohr, "Niels_Bohr"))

        'Alumnos.Add(New Alumno(15, "Enrico Fermi", "Italiano (naturalizado estadounidense)", "Universidad de Pisa",
        '                         New List(Of String) From {"Física experimental y teórica", "Matemáticas"},
        '                         New List(Of String) From {"Ética científica"},
        '                         My.Resources.Enrico_Fermi, "Enrico_Fermi"))

        'Alumnos.Add(New Alumno(16, "Georg Simon Ohm", "Alemán", "Universidad de Erlangen",
        '                         New List(Of String) From {"Electrofísica", "Rigor experimental"},
        '                         New List(Of String) From {"Reconocimiento", "Condiciones laborales precarias", "Rechazo Institucional"},
        '                         My.Resources.Georg_Simon_Ohm, "Georg_Simon_Ohm"))

        'Alumnos.Add(New Alumno(17, "Benjamín Franklin", "Estadounidense", "No asistio formalmente(Autodidacta)",
        '                         New List(Of String) From {"Física", "filosofía natural"},
        '                         New List(Of String) From {"Matemáticas Formal"},
        '                         My.Resources.Benjamín_Franklin, "Benjamín_Franklin"))

        'Alumnos.Add(New Alumno(18, "Galileo Galilei", "Italiano", "Universidad de Pisa",
        '                         New List(Of String) From {"Matemáticas", "astronomía"},
        '                         New List(Of String) From {"Filosofía aristotélica (criticada por él)"},
        '                         My.Resources.Galileo_Galilei, "Galileo_Galilei"))
    End Sub
    'Alumnos.Add(New Alumno(2, "Albert Einstein", "Aleman. Post. Suizo y Estadounidense", "Politécnico de Zúrich",
    '                      New List(Of String) From {"Física, matemáticas"},
    '                      New List(Of String) From {"Idiomas y Biología"},
    '                      Image.FromFile(IO.Path.Combine("C:\Users\BLACKTERZ\Documents\prueba base de datos\base de datos\base de datos\Resources\Albert Einstein.png")), ""))
    'Alumnos.Add(New Alumno(3, "Isaac Newton", "Inglés", "Trinity College, Cambridge",
    '                      New List(Of String) From {"Matemáticas, Física"},
    '                      New List(Of String) From {"Oratoria y Relaciones Personales"},
    '                      Image.FromFile(IO.Path.Combine("C:\Users\BLACKTERZ\Documents\prueba base de datos\base de datos\base de datos\Resources\Isaac_Newton.png")), ""))

    'Alumnos.Add(New Alumno(4, "Nikola tesla", "Serbio (Imperio Austrohúngaro), luego estadounidense", "Politécnico de Graz (incompleto)",
    '                        New List(Of String) From {"Física, mecánica"},
    '                        New List(Of String) From {"Finanzas y relaciones comerciales"},
    '                        Image.FromFile(IO.Path.Combine("C:\Users\BLACKTERZ\Documents\prueba base de datos\base de datos\base de datos\Resources\Nikolas_Tesla.png")), ""))
    '' numero 5
    'Alumnos.Add(New Alumno(5, "Charles Darwin", "Británico", "Universidad de Cambridge",
    '                        New List(Of String) From {"Biología, Geologia"},
    '                        New List(Of String) From {"Medicina (La abandono)"},
    '                        Image.FromFile(IO.Path.Combine("C:\Users\BLACKTERZ\Documents\prueba base de datos\base de datos\base de datos\Resources\Charles_Darwin.png")), ""))

    'Alumnos.Add(New Alumno(6, "Marie Curie", "Polaca, post. Francesa", "Universidad de París",
    '                        New List(Of String) From {"Física, Química"},
    '                        New List(Of String) From {"Frances (al inicio)"},
    '                        Image.FromFile(IO.Path.Combine("C:\Users\BLACKTERZ\Documents\prueba base de datos\base de datos\base de datos\Resources\Marie_Curie.png")), ""))

    'Alumnos.Add(New Alumno(7, "Alan Turing", "Británico", "Universidad de Cambridge",
    '                        New List(Of String) From {"Matemáticas, Lógica"},
    '                        New List(Of String) From {"Habilidades sociales"},
    '                        Image.FromFile(IO.Path.Combine("C:\Users\BLACKTERZ\Documents\prueba base de datos\base de datos\base de datos\Resources\Alan Turing.png")), ""))

    'Alumnos.Add(New Alumno(8, "Stephen Hawking", "Británico", "Oxford y Cambridge",
    '                        New List(Of String) From {"Física, Cosmologia"},
    '                        New List(Of String) From {"Desarrollo de la ELA (Esclerosis Lateral Amiotrófica alrededor de los 21Años"},
    '                        Image.FromFile(IO.Path.Combine("C:\Users\BLACKTERZ\Documents\prueba base de datos\base de datos\base de datos\Resources\Stephen_Hawking.png")), ""))

    'Alumnos.Add(New Alumno(9, "Richard Feynman", "Estadounidense", "MIT y Princeton",
    '                        New List(Of String) From {"Matemáticas, Ciencias, Electronica"},
    '                        New List(Of String) From {"Escrtura Formal"},
    '                        Image.FromFile(IO.Path.Combine("C:\Users\BLACKTERZ\Documents\prueba base de datos\base de datos\base de datos\Resources\Richard_Feynman.png")), ""))
    '' numero 10
    'Alumnos.Add(New Alumno(10, "Robert Oppenheimer", "Estadounidense", "Harvard y Gotinga",
    '                        New List(Of String) From {"Literatura, Filosofía y Química"},
    '                        New List(Of String) From {"Trabajo práctico y relaciones políticas"},
    '                        Image.FromFile(IO.Path.Combine("C:\Users\BLACKTERZ\Documents\prueba base de datos\base de datos\base de datos\Resources\Robert_Oppenheimer.png")), ""))

    'Alumnos.Add(New Alumno(11, "Carl Sagan", "Estadounidense", "Universidad de Chicago",
    '                       New List(Of String) From {"Ciencias, comunicación"},
    '                       New List(Of String) From {"Matemáticas puras"},
    '                       Image.FromFile(IO.Path.Combine("C:\Users\BLACKTERZ\Documents\prueba base de datos\base de datos\base de datos\Resources\Carl_Sagan.png")), ""))

    'Alumnos.Add(New Alumno(12, "Gregor Mendel", "Autriaco(Actual República Checa)", "Universidad de Viena",
    '                        New List(Of String) From {"Biología, estadística"},
    '                        New List(Of String) From {"Examenes Estatales, Física"},
    '                        Image.FromFile(IO.Path.Combine("C:\Users\BLACKTERZ\Documents\prueba base de datos\base de datos\base de datos\Resources\Gregor_Mendel.png")), ""))

    'Alumnos.Add(New Alumno(13, "Werner Heisenberg", "Aleman", "Universidad de Múnich",
    '                        New List(Of String) From {"Matemáticas avanzadas, Física"},
    '                        New List(Of String) From {"Política, Diplomacia"},
    '                        Image.FromFile(IO.Path.Combine("C:\Users\BLACKTERZ\Documents\prueba base de datos\base de datos\base de datos\Resources\Werner_Heisenberg.png")), ""))

    'Alumnos.Add(New Alumno(14, "Niels Bohr", "Danés", "Universidad de Copenhague",
    '                        New List(Of String) From {"Física, Pensamiento Abstracto"},
    '                        New List(Of String) From {"Expresion oral y escrita"},
    '                        Image.FromFile(IO.Path.Combine("C:\Users\BLACKTERZ\Documents\prueba base de datos\base de datos\base de datos\Resources\Niels_Bohr.png")), ""))

    'Alumnos.Add(New Alumno(15, "Enrico Fermi", "Italiano (naturalizado estadounidense)", "Universidad de Pisa",
    '                        New List(Of String) From {"Física experimental y teórica, Matemáticas"},
    '                        New List(Of String) From {"Ética científica"},
    '                        Image.FromFile(IO.Path.Combine("C:\Users\BLACKTERZ\Documents\prueba base de datos\base de datos\base de datos\Resources\Enrico_Fermi.png")), ""))
    ' '' numero 16
    'Alumnos.Add(New Alumno(16, "Georg Simon Ohm", "Alemán", "Universidad de Erlangen",
    '                        New List(Of String) From {"Electrofísica, Rigor experimental"},
    '                        New List(Of String) From {"Reconocimiento, Condiciones laborales precarias, Rechazo Institucional"},
    '                        Image.FromFile(IO.Path.Combine("C:\Users\BLACKTERZ\Documents\prueba base de datos\base de datos\base de datos\Resources\Enrico_Fermi.png")), ""))
    '' numero 17
    'Alumnos.Add(New Alumno(17, "Benjamín Franklin", "Estadounidense", "No asistio formalmente(Autodidacta)",
    '                       New List(Of String) From {"Física, filosofía natural"},
    '                       New List(Of String) From {"Matemáticas Formal"},
    '                       Image.FromFile(IO.Path.Combine("C:\Users\BLACKTERZ\Documents\prueba base de datos\base de datos\base de datos\Resources\Benjamín_Franklin.png")), ""))

    '' numero 18
    'Alumnos.Add(New Alumno(18, "Galileo Galilei", "Italiano", "Universidad de Pisa",
    '                       New List(Of String) From {"Matemáticas, astronomía"},
    '                       New List(Of String) From {"Filosofía aristotélica (criticada por él)"},
    '                       Image.FromFile(IO.Path.Combine("C:\Users\BLACKTERZ\Documents\prueba base de datos\base de datos\base de datos\Resources\Galileo_Galilei.png")), ""))


    ''Alumnos.Add(New Alumno("Carl Sagan", "ruso", "DATO CURIOSO:", "Divulgador Cientifico", New List(Of String) From {"Biología", "Química"}, Image.FromFile(IO.Path.Combine("C:\Users\BLACKTERZ\Documents\prueba base de datos\base de datos\base de datos\Resources\holograma.png"))))


    Public Function BuscarAlumno(ByVal nombre As String) As Alumno
        Return Alumnos.FirstOrDefault(Function(a) a.Nombre.ToLower() = nombre.ToLower())
    End Function
End Class
