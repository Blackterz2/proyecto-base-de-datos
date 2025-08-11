Public Class DatosProf
    Public Shared Profesores As List(Of Profesor)

    Public Sub New()
        Profesores = New List(Of Profesor)()

        Profesores.Add(New Profesor(1, "Dimitri Mendeléiev", "Es conocido por haber creado una versión temprana de la Tabla Periódica de los Elementos.", "Químico",
                                    New List(Of String) From {"Ideó la tabla periódica tras un sueño donde los elementos se organizaban por peso atómico."},
                                    New List(Of String) From {"Predicciones erradas de algunos elementos"},
                                    My.Resources.dmitri_mendeléyev2, "dmitri_mendeléyev2", ""))

        Profesores.Add(New Profesor(2, "Albert Einstein", "Teoría de la relatividad y efecto fotoeléctrico", "Físico teórico, matemático, diplomático y profesor",
                                     New List(Of String) From {"No le gustaban las matemáticas. Al parecer, Einstein tenía dificultades para leer con fluidez y era considerado apático en la escuela. rechazó la oferta de ser presidente de Israel."},
                                     New List(Of String) From {"rechazo a la naturaleza aleatoria del universo y su introducción de la constante cosmológica en la teoría de la relatividad general"},
                                     My.Resources.Albert_Einstein2, "Albert_Einstein2", ""))

        Profesores.Add(New Profesor(3, "Isaac Newton", " Fue responsable de elaborar muchos de los principios de la luz visible y las leyes del movimiento, y de contribuir al cálculo", "Físico, Matemático, Inventor, Alquimista y Teólogo",
                                     New List(Of String) From {"Pasó años estudiando la Biblia y buscando códigos ocultos en ella.", "Los relojes de sol eran un desafío intelectual para el joven Isaac, lo que demuestra su interés por el tiempo y la medición"},
                                     New List(Of String) From {"Consideró que la gravedad era una fuerza que actuaba a distancia entre objetos, sin necesidad de un medio para transmitirla. Einstein más tarde demostró que la gravedad se debe a la curvatura del espacio-tiempo.", "Newton era un ferviente alquimista y creía en la posibilidad de transmutar los metales en oro"},
                                     My.Resources.IsaacNewton2, "IsaacNewton2", ""))

        Profesores.Add(New Profesor(4, "Nikola tesla", "Diseño del sistema de suministro de electricidad de corriente alterna, bobina de Tesla y el motor de inducción", "Físico, Matemático, Ingeniero Eléctrico y Mecánico",
                                     New List(Of String) From {"Nació durante una tormenta eléctrica.", "Tesla era extremadamente limpio y germofóbico, pero a la vez tenía un gran miedo a los médicos, incluso se negaba a buscar ayuda médica después de un accidente."},
                                     New List(Of String) From {"Pensó que el átomo no podía dividirse", "Tesla no estaba de acuerdo con Einstein: Sostengo que el espacio no puede curvarse, por la sencilla razón de que no puede tener propiedades"},
                                     My.Resources.Nikolas_Tesla2, "Nikolas_Tesla2", ""))

        Profesores.Add(New Profesor(5, "Charles Darwin", "Teoría de la evolución por selección natural", "Naturalista",
                                     New List(Of String) From {"Naturalista en el viaje: A pesar de no ser oficial, Darwin jugó un papel importante en la expedición, recopilando datos y observaciones que luego formaron parte de su teoría de la evolución"},
                                     New List(Of String) From {"Su teoría de la pangénesis, sobre la herencia de características adquiridas, fue refutada por la genética mendeliana. También se equivocó en su interpretación de la selección sexual en las aves, atribuyendo la coloración brillante de los machos a la preferencia de las hembras", "Ignoró la genética por desconocimiento"},
                                     My.Resources.Charles_Darwin2, "Charles_Darwin2", ""))

        Profesores.Add(New Profesor(6, "Marie Curie", "Investigaciones sobre la radiactividad y por el descubrimiento de los elementos radio y polonio", "Física, Química y pionera en el estudio de la Radiactividad",
                                     New List(Of String) From {"Fue la primera persona en ganar dos Premios Nobel en dos ciencias distintas."},
                                     New List(Of String) From {"Subestimación del peligro de la radiactividad. Por lo tanto, sus cuadernos y todos los estos documentos que toco son radiactivos. Agregando que sus resto también eran extremadamente radiactivos"},
                                     My.Resources.Marie_Curie2, "Marie_Curie2", ""))

        Profesores.Add(New Profesor(7, "Alan Turing", "Su trabajo como matemático, lógico, criptógrafo, informático teórico, filósofo y biólogo teórico. Se le considera el padre de la informática y la inteligencia artificial", "Matemático, criptógrafo",
                                     New List(Of String) From {"logró desbloquear los códigos secretos de los submarinos alemanes durante la Segunda Guerra Mundial", "Turing desarrolló la máquina de Turing, un modelo teórico de computación que es la base de las computadoras modernas"},
                                     New List(Of String) From {"Fue un hombre que sufrió las consecuencias de la homofobia en el Reino Unido"},
                                     My.Resources.Alan_Turing2, "Alan_Turing2", ""))

        Profesores.Add(New Profesor(8, "Stephen Hawking", "sus trabajos en cosmología y física teórica, especialmente por sus investigaciones sobre los agujeros negros y la radiación de Hawking", "Físico teórico, cosmólogo",
                                     New List(Of String) From {"La biología no era su fuerte: Su padre esperaba que estudiara medicina, pero a Stephen no le gustaba la biología, la consideraba demasiado inexacta y descriptiva ", "Vivió más de 50 años con ELA, superando todas las expectativas médicas."},
                                     New List(Of String) From {"Inicialmente, Hawking sostuvo que la información dentro de un agujero negro se perdía para siempre. Sin embargo, investigaciones posteriores demostraron que esto no es así, y que la información se conserva en algún lugar, posiblemente en la radiación que emiten los agujeros negro"},
                                     My.Resources.Stephen_Hawking2, "Stephen_Hawking2", ""))

        Profesores.Add(New Profesor(9, "Richard Feynman", "Sus contribuciones a la electrodinámica cuántica, la formulación de los diagramas de Feynman y por su capacidad de comunicación científica", "Físico teórico",
                                     New List(Of String) From {"Era muy bueno tocando el bongó. No era raro escucharlo de noche, en medio del desierto, haciendo retumbar el instrumento, mientras se armaba la bomba atómica, en el laboratorio cercano"},
                                     New List(Of String) From {"Minimizar riesgos en el accidente del Challenger: La opinión de Feynman, aunque basada en evidencia, fue considerada como una crítica destructiva por algunos miembros del equipo y por la NASA.", "Su honesta opinión, aunque fundamental para entender la causa de la tragedia y evitar futuros accidentes, no fue bien recibida en un entorno donde la seguridad y la confianza en la tecnología estaban en juego"},
                                     My.Resources.Richard_Feynman2, "Richard_Feynman2", ""))

        Profesores.Add(New Profesor(10, "Robert Oppenheimer", "Dirigir el Proyecto Manhattan, que desarrolló la primera bomba atómica durante la Segunda Guerra Mundial." & vbCrLf & "Llamado PADRE DE LA BOMBA ATOMICA", "físico teórico",
                                     New List(Of String) From {"fue profundamente influenciado por el Bhagavad Gita, un texto sagrado del hinduismo. En particular, una cita del Gita resonó con él mientras observaba la primera detonación de una bomba atómica: 'Ahora me he convertido en la Muerte, el destructor de mundos' "},
                                     New List(Of String) From {"Oppenheimer fue un defensor de las libertades civiles y se acercó a la Unión Soviética en la década de 1930, lo que le atrajo la atención del FBI y lo colocó en una lista de 'personas susceptibles de ser retenidas'"},
                                     My.Resources.Oppenheimer2, "Oppenheimer2", ""))

        Profesores.Add(New Profesor(11, "Carl Sagan", "Promoción de la ciencia, astrobiología", "Astrónomo, divulgador científico",
                                     New List(Of String) From {"Su serie Cosmos fue vista por más de 500 millones de personas en 60 países."},
                                     New List(Of String) From {"Excesiva simplificación según colegas"},
                                     My.Resources.carl_sagan2, "carl_sagan2", ""))

        Profesores.Add(New Profesor(12, "Gregor Mendel", "Fundador de la genética moderna", "Monje y botánico",
                                     New List(Of String) From {"Cultivaba y cruzaba guisantes en secreto dentro del monasterio."},
                                     New List(Of String) From {"Poca difusión de su trabajo"},
                                     My.Resources.gregor_mendel2, "gregor_mendel2", ""))

        Profesores.Add(New Profesor(13, "Werner Heisenberg", "Principio de incertidumbre", "Físico",
                                     New List(Of String) From {"Fue interrogado por la CIA bajo el programa ""Alsos"" durante la Segunda Guerra Mundial"},
                                     New List(Of String) From {"Participación en el programa nuclear nazi (ambigua)"},
                                     My.Resources.Werner_Heisenberg2, "Werner_Heisenberg2", ""))

        Profesores.Add(New Profesor(14, "Niels Bohr", "Modelo atómico y teoría cuántica", "Físico",
                                     New List(Of String) From {"Ocultó científicos judíos en su laboratorio durante el nazismo."},
                                     New List(Of String) From {"Choques filosóficos con Einstein"},
                                     My.Resources.Niels_Bohr2, "Niels_Bohr2", ""))

        Profesores.Add(New Profesor(15, "Enrico Fermi", "Primer reactor nuclear", "Físico",
                                     New List(Of String) From {"Calculaba explosiones nucleares estimando el movimiento de papeles al viento."},
                                     New List(Of String) From {"Participación en el desarrollo de armas nucleares"},
                                     My.Resources.Enrico_Fermi2, "Enrico_Fermi2", ""))

        Profesores.Add(New Profesor(16, "Georg Simon Ohm", "Creador de la Ley de Ohm", "Físico y matemático",
                                     New List(Of String) From {"Su trabajo fue tan menospreciado que renunció a su cátedra por frustración."},
                                     New List(Of String) From {"Publicó en un medio poco conocido y fue ignorado por años", "Ohm eligió publicar su teoría en una obra densa, matemática y difícil de leer incluso para físicos de la época, en lugar de artículos accesibles o demostraciones más prácticas."},
                                     My.Resources.Georg_Ohm2, "Georg_Ohm2", ""))


        'Profesores.Add(New Profesor(2, "Albert Einstein", "Teoría de la relatividad y efecto fotoeléctrico", "Físico teórico, matemático, diplomático y profesor",
        '                            New List(Of String) From {"No le gustaban las matemáticas. Al parecer, Einstein tenía dificultades para leer con fluidez y era considerado apático en la escuela. rechazó la oferta de ser presidente de Israel."},
        '                            New List(Of String) From {"rechazo a la naturaleza aleatoria del universo y su introducción de la constante cosmológica en la teoría de la relatividad general"},
        '                            Image.FromFile(IO.Path.Combine("C:\Users\BLACKTERZ\Documents\prueba base de datos\base de datos\base de datos\Resources\Albert_Einstein2.jpg")), ""))

        'Profesores.Add(New Profesor(3, "Isaac Newton", " Fue responsable de elaborar muchos de los principios de la luz visible y las leyes del movimiento, y de contribuir al cálculo", "Físico, Matemático, Inventor, Alquimista y Teólogo",
        '                            New List(Of String) From {"Pasó años estudiando la Biblia y buscando códigos ocultos en ella." & vbCrLf & vbCrLf & "Los relojes de sol eran un desafío intelectual para el joven Isaac, lo que demuestra su interés por el tiempo y la medición"},
        '                            New List(Of String) From {"Consideró que la gravedad era una fuerza que actuaba a distancia entre objetos, sin necesidad de un medio para transmitirla. Einstein más tarde demostró que la gravedad se debe a la curvatura del espacio-tiempo." & vbCrLf & "Newton era un ferviente alquimista y creía en la posibilidad de transmutar los metales en oro"},
        '                            Image.FromFile(IO.Path.Combine("C:\Users\BLACKTERZ\Documents\prueba base de datos\base de datos\base de datos\Resources\IsaacNewton2.jpg")), ""))

        'Profesores.Add(New Profesor(4, "Nikola tesla", "Diseño del sistema de suministro de electricidad de corriente alterna,  bobina de Tesla y el motor de inducción", "Físico, Matemático, Ingeniero Eléctrico y Mecánico",
        '                            New List(Of String) From {"Nació durante una tormenta eléctrica." & vbCrLf & "Tesla era extremadamente limpio y germofóbico, pero a la vez tenía un gran miedo a los médicos, incluso se negaba a buscar ayuda médica después de un accidente."},
        '                            New List(Of String) From {"Pensó que el átomo no podía dividirse" & vbCrLf & "Tesla no estaba de acuerdo con Einstein: Sostengo que el espacio no puede curvarse, por la sencilla razón de que no puede tener propiedades"},
        '                            Image.FromFile(IO.Path.Combine("C:\Users\BLACKTERZ\Documents\prueba base de datos\base de datos\base de datos\Resources\Nikolas Tesla2.jpeg")), ""))

        'Profesores.Add(New Profesor(5, "Charles Darwin", "Teoría de la evolución por selección natural", "Naturalista",
        '                            New List(Of String) From {"Naturalista en el viaje: A pesar de no ser oficial, Darwin jugó un papel importante en la expedición, recopilando datos y observaciones que luego formaron parte de su teoría de la evolución"},
        '                            New List(Of String) From {"Su teoría de la pangénesis, sobre la herencia de características adquiridas, fue refutada por la genética mendeliana. También se equivocó en su interpretación de la selección sexual en las aves, atribuyendo la coloración brillante de los machos a la preferencia de las hembras" & vbCrLf & vbCrLf & "Ignoró la genética por desconocimiento"},
        '                            Image.FromFile(IO.Path.Combine("C:\Users\BLACKTERZ\Documents\prueba base de datos\base de datos\base de datos\Resources\Charles_Darwin2.jpg")), ""))

        'Profesores.Add(New Profesor(6, "Marie Curie", "Investigaciones sobre la radiactividad y por el descubrimiento de los elementos radio y polonio", "Física, Química y pionera en el estudio de la Radiactividad",
        '                           New List(Of String) From {"Fue la primera persona en ganar dos Premios Nobel en dos ciencias distintas."},
        '                           New List(Of String) From {"Subestimación del peligro de la radiactividad. Por lo tanto, sus cuadernos y todos los estos documentos que toco son  radiactivos. Agregando que sus resto  también eran extremadamente radiactivos"},
        '                           Image.FromFile(IO.Path.Combine("C:\Users\BLACKTERZ\Documents\prueba base de datos\base de datos\base de datos\Resources\Marie-Curie2.jpg")), ""))

        'Profesores.Add(New Profesor(7, "Alan Turing", "Su trabajo como matemático, lógico, criptógrafo, informático teórico, filósofo y biólogo teórico. Se le considera el padre de la informática y la inteligencia artificial", "Matemático, criptógrafo",
        '                           New List(Of String) From {"logró desbloquear los códigos secretos de los submarinos alemanes durante la Segunda Guerra Mundial" & vbCrLf & "Turing desarrolló la máquina de Turing, un modelo teórico de computación que es la base de las computadoras modernas"},
        '                           New List(Of String) From {"Fue un hombre que sufrió las consecuencias de la homofobia en el Reino Unido"},
        '                           Image.FromFile(IO.Path.Combine("C:\Users\BLACKTERZ\Documents\prueba base de datos\base de datos\base de datos\Resources\Alan_Turing2.jpg")), ""))

        'Profesores.Add(New Profesor(8, "Stephen Hawking", "sus trabajos en cosmología y física teórica, especialmente por sus investigaciones sobre los agujeros negros y la radiación de Hawking", "Físico teórico, cosmólogo",
        '                           New List(Of String) From {"La biología no era su fuerte: Su padre esperaba que estudiara medicina, pero a Stephen no le gustaba la biología, la consideraba demasiado inexacta y descriptiva " & vbCrLf & "Vivió más de 50 años con ELA, superando todas las expectativas médicas."},
        '                           New List(Of String) From {"Inicialmente, Hawking sostuvo que la información dentro de un agujero negro se perdía para siempre. Sin embargo, investigaciones posteriores demostraron que esto no es así, y que la información se conserva en algún lugar, posiblemente en la radiación que emiten los agujeros negro"},
        '                           Image.FromFile(IO.Path.Combine("C:\Users\BLACKTERZ\Documents\prueba base de datos\base de datos\base de datos\Resources\Stephen_Hawking2.jpg")), ""))

        'Profesores.Add(New Profesor(9, "Richard Feynman", "Sus contribuciones a la electrodinámica cuántica, la formulación de los diagramas de Feynman y por su capacidad de comunicación científica", "Físico teórico",
        '                           New List(Of String) From {"Era muy bueno tocando el bongó. No era raro escucharlo de noche, en medio del desierto, haciendo retumbar el instrumento, mientras se armaba la bomba atómica, en el laboratorio cercano"},
        '                           New List(Of String) From {"Minimizar riesgos en el accidente del Challenger: La opinión de Feynman, aunque basada en evidencia, fue considerada como una crítica destructiva por algunos miembros del equipo y por la NASA." & vbCrLf & "Su honesta opinión, aunque fundamental para entender la causa de la tragedia y evitar futuros accidentes, no fue bien recibida en un entorno donde la seguridad y la confianza en la tecnología estaban en juego"},
        '                           Image.FromFile(IO.Path.Combine("C:\Users\BLACKTERZ\Documents\prueba base de datos\base de datos\base de datos\Resources\Richard_Feynman2.jpg")), ""))

        'Profesores.Add(New Profesor(10, "Robert Oppenheimer", "Dirigir el Proyecto Manhattan, que desarrolló la primera bomba atómica durante la Segunda Guerra Mundial." & vbCrLf & "Llamado PADRE DE LA BOMBA ATOMICA", "físico teórico",
        '                           New List(Of String) From {"fue profundamente influenciado por el Bhagavad Gita, un texto sagrado del hinduismo. En particular, una cita del Gita resonó con él mientras observaba la primera detonación de una bomba atómica: 'Ahora me he convertido en la Muerte, el destructor de mundos' "},
        '                           New List(Of String) From {"Oppenheimer fue un defensor de las libertades civiles y se acercó a la Unión Soviética en la década de 1930, lo que le atrajo la atención del FBI y lo colocó en una lista de 'personas susceptibles de ser retenidas'"},
        '                           Image.FromFile(IO.Path.Combine("C:\Users\BLACKTERZ\Documents\prueba base de datos\base de datos\base de datos\Resources\Oppenheimer2.jpg")), ""))
        ''numero 11
        'Profesores.Add(New Profesor(11, "Carl Sagan", "Promoción de la ciencia, astrobiología", "Astrónomo, divulgador científico",
        '                           New List(Of String) From {"Su serie Cosmos fue vista por más de 500 millones de personas en 60 países."},
        '                           New List(Of String) From {"Excesiva simplificación según colegas"},
        '                           Image.FromFile(IO.Path.Combine("C:\Users\BLACKTERZ\Documents\prueba base de datos\base de datos\base de datos\Resources\carl_sagan2.jpg")), ""))

        ''numero 12
        'Profesores.Add(New Profesor(12, "Gregor Mendel", "Fundador de la genética moderna", "Monje y botánico",
        '                           New List(Of String) From {"Cultivaba y cruzaba guisantes en secreto dentro del monasterio."},
        '                           New List(Of String) From {"Poca difusión de su trabajo"},
        '                           Image.FromFile(IO.Path.Combine("C:\Users\BLACKTERZ\Documents\prueba base de datos\base de datos\base de datos\Resources\gregor-mendel2.jpg")), ""))
        ''numero 13
        'Profesores.Add(New Profesor(13, "Werner Heisenberg", "Principio de incertidumbre", "Físico",
        '                           New List(Of String) From {"Fue interrogado por la CIA bajo el programa ""Alsos"" durante la Segunda Guerra Mundial"},
        '                           New List(Of String) From {"Participación en el programa nuclear nazi (ambigua)"},
        '                           Image.FromFile(IO.Path.Combine("C:\Users\BLACKTERZ\Documents\prueba base de datos\base de datos\base de datos\Resources\Werner_Heisenberg2.jpg")), ""))

        ''numero 14
        'Profesores.Add(New Profesor(14, "Niels Bohr", "Modelo atómico y teoría cuántica", "Físico",
        '                           New List(Of String) From {"Ocultó científicos judíos en su laboratorio durante el nazismo."},
        '                           New List(Of String) From {"Choques filosóficos con Einstein"},
        '                           Image.FromFile(IO.Path.Combine("C:\Users\BLACKTERZ\Documents\prueba base de datos\base de datos\base de datos\Resources\Niels_Bohr2.jpg")), ""))


        ''numero 15
        'Profesores.Add(New Profesor(15, "Enrico Fermi", "Primer reactor nuclear", "Físico",
        '                           New List(Of String) From {"Calculaba explosiones nucleares estimando el movimiento de papeles al viento."},
        '                           New List(Of String) From {"Participación en el desarrollo de armas nucleares"},
        '                           Image.FromFile(IO.Path.Combine("C:\Users\BLACKTERZ\Documents\prueba base de datos\base de datos\base de datos\Resources\Enrico_Fermi2.jpg")), ""))

        ''numero 16
        'Profesores.Add(New Profesor(16, "Georg Simon Ohm", "Creador de la Ley de Ohm", "Físico y matemático",
        '                           New List(Of String) From {"Su trabajo fue tan menospreciado que renunció a su cátedra por frustración."},
        '                           New List(Of String) From {"Publicó en un medio poco conocido y fue ignorado por años" & vbCrLf & "Ohm eligió publicar su teoría en una obra densa, matemática y difícil de leer incluso para físicos de la época, en lugar de artículos accesibles o demostraciones más prácticas."},
        '                           Image.FromFile(IO.Path.Combine("C:\Users\BLACKTERZ\Documents\prueba base de datos\base de datos\base de datos\Resources\Georg_Ohm2.jpg")), ""))

        'Profesores.Add(New Profesor("Dimitri Mendeléiev", " ", "",
        '                           New List(Of String) From {""},
        '                           New List(Of String) From {"Predicciones erradas de algunos elementos"},
        '                           Image.FromFile(IO.Path.Combine("C:\Users\BLACKTERZ\Documents\prueba base de datos\base de datos\base de datos\Resources\.jpg")), ""))

    End Sub

    Public Function BuscarProfesor(ByVal nombre As String) As Profesor
        Return Profesores.FirstOrDefault(Function(a) a.Nombre.ToLower() = nombre.ToLower())
    End Function
End Class
