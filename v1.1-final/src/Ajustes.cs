using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using MelonLoader;
using MelonLoader.Utils;

namespace CloneHeroMod
{
    // Ajustes del mod dentro del settings.ini del juego, en su propia seccion
    // [mods].
    //
    // Se leen y escriben directamente en vez de registrarlos en el sistema de
    // ajustes del juego, porque en esta version ese sistema esta ofuscado y es
    // ademas declarativo (settings_schema.json). Comprobado que el juego
    // CONSERVA las claves que no conoce: se anadio una de prueba, se arranco y
    // se cerro limpiamente, y seguia ahi.
    //
    // Aun asi hay una copia de respaldo en la carpeta de MelonLoader: si alguna
    // version futura del juego decidiera limpiar lo que no reconoce, el valor
    // del usuario no se pierde y se vuelve a escribir solo.
    public static class Ajustes
    {
        public const string Seccion = "mods";
        public const string ClaveReferenceNps = "difficulty_reference_nps";
        public const string ClaveSlideshow = "menu_bg_slideshow";
        public const string ClaveSlideshowSegundos = "menu_bg_slideshow_seconds";
        public const string ClaveSfxFin = "finished_song_sfx";
        public const string ClaveMostrarDificultad = "show_difficulty";
        public const string ClaveMostrarRacha = "show_cool_note_streak";
        public const string ClaveRachaTamano = "note_streak_size";
        public const string ClaveRachaColor = "note_streak_color";
        public const string ClaveRachaFuente = "note_streak_font";
        public const string ClaveMostrarEstrella = "show_cool_star_power";
        public const string ClaveEstrellaTamano = "star_power_size";
        public const string ClaveEstrellaColor = "star_power_color";
        public const string ClaveEstrellaFuente = "star_power_font";
        public const string ClaveRachaFps = "note_streak_fps";
        public const string ClaveEstrellaFps = "star_power_fps";
        public const string ClaveMostrarTiempo = "show_time_display";
        public const string ClaveTiempoTamano = "time_display_size";
        public const string ClaveTiempoColor = "time_display_color";
        public const string ClaveTiempoFuente = "time_display_font";
        public const string ClaveComprobar = "check_for_updates";
        public const string ClaveVolumenSfx = "finished_song_sfx_volume";
        public const string ClaveCancionAleatoria = "random_starting_song";

        public const float SlideshowPorDefecto = 1f;         // encendido (0 = apagado)
        public const float SegundosPorDefecto = 300f;        // 5 minutos
        public const float SegundosMin = 5f;
        public const float SegundosMax = 86400f;

        private static float sfxFin = 1f;
        private static float mostrarDificultad = 1f;
        private static float mostrarRacha = 1f;
        private static float rachaTamano = RachaTamanoPorDefecto;
        private static string rachaColor = RachaColorPorDefecto;
        private static string rachaFuente = "";
        private static float mostrarEstrella = 1f;
        private static float estrellaTamano = EstrellaTamanoPorDefecto;
        private static string estrellaColor = EstrellaColorPorDefecto;
        private static string estrellaFuente = "";
        private static float rachaFps = FpsPorDefecto;
        private static float estrellaFps = FpsPorDefecto;
        private static float mostrarTiempo = 1f;
        private static float tiempoTamano = TiempoTamanoPorDefecto;
        private static string tiempoColor = TiempoColorPorDefecto;
        private static string tiempoFuente = "";
        private static float comprobar = 1f;
        private static float volumenSfx = 1f;
        private static float cancionAleatoria;      // apagada por defecto
        private static float slideshow;
        private static float slideshowSegundos = SegundosPorDefecto;

        // Volumen del sonido de fin de cancion, 0..1. Ajustable a mano en
        // settings.ini porque el escalador del juego no basta por si solo.
        public static float VolumenSfx
        {
            get
            {
                if (!cargado) { Cargar(); }
                return volumenSfx;
            }
        }

        // Desde su fila de Settings > Audio.
        public static void GuardarVolumenSfx(float volumen)
        {
            try
            {
                volumenSfx = Math.Max(0f, Math.Min(1f, volumen));
                EscribirClave(RutaSettings(), Seccion, ClaveVolumenSfx, volumenSfx);
            }
            catch (Exception ex)
            {
                MelonLogger.Warning("[Ajustes] guardar volumen sfx: " + ex.Message);
            }
        }

        // Porcentaje de cada efecto del juego (VolumenEfectos), 0..1, una clave
        // por grupo en [mods]. Se lee la primera vez que se pide y, si no esta,
        // se escribe al 100 %.
        private static readonly System.Collections.Generic.Dictionary<string, float> volumenesEfecto =
            new System.Collections.Generic.Dictionary<string, float>();

        public static float VolumenEfecto(string clave)
        {
            float v;
            if (volumenesEfecto.TryGetValue(clave, out v))
            {
                return v;
            }
            try
            {
                v = LeerOEscribir(RutaSettings(), clave, 1f, 0f, 1f);
            }
            catch (Exception ex)
            {
                v = 1f;
                MelonLogger.Warning("[Ajustes] leer " + clave + ": " + ex.Message);
            }
            volumenesEfecto[clave] = v;
            return v;
        }

        public static void GuardarVolumenEfecto(string clave, float volumen)
        {
            try
            {
                float v = Math.Max(0f, Math.Min(1f, volumen));
                volumenesEfecto[clave] = v;
                EscribirClave(RutaSettings(), Seccion, clave, v);
            }
            catch (Exception ex)
            {
                MelonLogger.Warning("[Ajustes] guardar " + clave + ": " + ex.Message);
            }
        }

        // Cancion al azar resaltada al abrir la lista tras arrancar o escanear
        // (CancionAleatoria). Se conmuta desde Settings > General.
        public static bool CancionAleatoria
        {
            get
            {
                if (!cargado) { Cargar(); }
                return cancionAleatoria >= 0.5f;
            }
        }

        public static void GuardarCancionAleatoria(bool activo)
        {
            try
            {
                cancionAleatoria = activo ? 1f : 0f;
                EscribirClave(RutaSettings(), Seccion, ClaveCancionAleatoria, cancionAleatoria);
            }
            catch (Exception ex)
            {
                MelonLogger.Warning("[Ajustes] guardar cancion aleatoria: " + ex.Message);
            }
        }

        public static bool SfxFinActivo
        {
            get
            {
                if (!cargado) { Cargar(); }
                return sfxFin >= 0.5f;
            }
        }

        public static void GuardarSfxFin(bool activo)
        {
            try
            {
                sfxFin = activo ? 1f : 0f;
                EscribirClave(RutaSettings(), Seccion, ClaveSfxFin, sfxFin);
            }
            catch (Exception ex)
            {
                MelonLogger.Warning("[Ajustes] guardar sfx: " + ex.Message);
            }
        }

        // Muestra u oculta la etiqueta "Difficulty: X" del panel de informacion
        // de la cancion. Se conmuta desde Settings > Video.
        public static bool MostrarDificultad
        {
            get
            {
                if (!cargado) { Cargar(); }
                return mostrarDificultad >= 0.5f;
            }
        }

        public static void GuardarMostrarDificultad(bool activo)
        {
            try
            {
                mostrarDificultad = activo ? 1f : 0f;
                EscribirClave(RutaSettings(), Seccion, ClaveMostrarDificultad, mostrarDificultad);
            }
            catch (Exception ex)
            {
                MelonLogger.Warning("[Ajustes] guardar show difficulty: " + ex.Message);
            }
        }

        // Cartel de "50 Note Streak!" durante la cancion. Se conmuta desde
        // Settings > Video. Con esto apagado, la unica parte del mod que corre
        // durante la cancion no hace absolutamente nada.
        public static bool MostrarRacha
        {
            get
            {
                if (!cargado) { Cargar(); }
                return mostrarRacha >= 0.5f;
            }
        }

        public static void GuardarMostrarRacha(bool activo)
        {
            try
            {
                mostrarRacha = activo ? 1f : 0f;
                EscribirClave(RutaSettings(), Seccion, ClaveMostrarRacha, mostrarRacha);
            }
            catch (Exception ex)
            {
                MelonLogger.Warning("[Ajustes] guardar note streak: " + ex.Message);
            }
        }

        // Aspecto del cartel de racha. Se tocan a mano en settings.ini: son
        // gustos, y llenar el menu de filas para esto no compensa.
        public const float RachaTamanoPorDefecto = 72f;
        public const float RachaTamanoMin = 20f;
        public const float RachaTamanoMax = 200f;
        public const string RachaColorPorDefecto = "FFD14A";

        public static float RachaTamano
        {
            get
            {
                if (!cargado) { Cargar(); }
                return rachaTamano;
            }
        }

        public static string RachaColor
        {
            get
            {
                if (!cargado) { Cargar(); }
                return rachaColor;
            }
        }

        // Vacio = la del juego.
        public static string RachaFuente
        {
            get
            {
                if (!cargado) { Cargar(); }
                return rachaFuente;
            }
        }

        // Cartel de "Star Power Ready!". Mismo trato que el de racha: el
        // encendido en Settings > Gameplay y los gustos en el .ini. Azul por
        // defecto, el color del Star Power en la autopista.
        public const float EstrellaTamanoPorDefecto = 72f;
        public const string EstrellaColorPorDefecto = "33B5FF";

        public static bool MostrarEstrella
        {
            get
            {
                if (!cargado) { Cargar(); }
                return mostrarEstrella >= 0.5f;
            }
        }

        public static void GuardarMostrarEstrella(bool activo)
        {
            try
            {
                mostrarEstrella = activo ? 1f : 0f;
                EscribirClave(RutaSettings(), Seccion, ClaveMostrarEstrella, mostrarEstrella);
            }
            catch (Exception ex)
            {
                MelonLogger.Warning("[Ajustes] guardar star power: " + ex.Message);
            }
        }

        public static float EstrellaTamano
        {
            get
            {
                if (!cargado) { Cargar(); }
                return estrellaTamano;
            }
        }

        public static string EstrellaColor
        {
            get
            {
                if (!cargado) { Cargar(); }
                return estrellaColor;
            }
        }

        // Vacio = la del juego.
        public static string EstrellaFuente
        {
            get
            {
                if (!cargado) { Cargar(); }
                return estrellaFuente;
            }
        }

        // Fotogramas por segundo de las animaciones propias de los carteles
        // (una carpeta de imagenes en Custom/Textures, ver CartelImagen).
        public const float FpsPorDefecto = 10f;
        public const float FpsMin = 1f;
        public const float FpsMax = 60f;

        public static float RachaFps
        {
            get
            {
                if (!cargado) { Cargar(); }
                return rachaFps;
            }
        }

        public static float EstrellaFps
        {
            get
            {
                if (!cargado) { Cargar(); }
                return estrellaFps;
            }
        }

        // Reloj de la cancion ("1:25 / 2:30"), y su aspecto. Mismo trato que el
        // cartel de racha: el encendido va en el menu y los gustos en el .ini.
        public const float TiempoTamanoPorDefecto = 28f;
        public const float TiempoTamanoMin = 10f;
        public const float TiempoTamanoMax = 120f;
        public const string TiempoColorPorDefecto = "FFFFFF";

        public static bool MostrarTiempo
        {
            get
            {
                if (!cargado) { Cargar(); }
                return mostrarTiempo >= 0.5f;
            }
        }

        public static void GuardarMostrarTiempo(bool activo)
        {
            try
            {
                mostrarTiempo = activo ? 1f : 0f;
                EscribirClave(RutaSettings(), Seccion, ClaveMostrarTiempo, mostrarTiempo);
            }
            catch (Exception)
            {
            }
        }

        public static float TiempoTamano
        {
            get
            {
                if (!cargado) { Cargar(); }
                return tiempoTamano;
            }
        }

        public static string TiempoColor
        {
            get
            {
                if (!cargado) { Cargar(); }
                return tiempoColor;
            }
        }

        // Vacio = la del juego.
        public static string TiempoFuente
        {
            get
            {
                if (!cargado) { Cargar(); }
                return tiempoFuente;
            }
        }

        // Mirar al arrancar si hay version nueva del mod. Descarga el .dll
        // publicado (unos 100 KB) para compararlo con el instalado. Quien no
        // quiera trafico al arrancar lo apaga aqui.
        public static bool ComprobarActualizaciones
        {
            get
            {
                if (!cargado) { Cargar(); }
                return comprobar >= 0.5f;
            }
        }

        public static bool SlideshowActivo
        {
            get
            {
                if (!cargado) { Cargar(); }
                return slideshow >= 0.5f;
            }
        }

        public static float SlideshowSegundos
        {
            get
            {
                if (!cargado) { Cargar(); }
                return slideshowSegundos;
            }
        }

        public const float ReferenceNpsPorDefecto = 14f;
        public const float ReferenceNpsMin = 1f;
        public const float ReferenceNpsMax = 100f;

        private static float referenceNps = ReferenceNpsPorDefecto;
        private static bool cargado;

        public static float ReferenceNps
        {
            get
            {
                if (!cargado)
                {
                    Cargar();
                }
                return referenceNps;
            }
        }

        // Desde su fila de Settings > General. Las dificultades ya calculadas
        // siguen con la referencia vieja hasta el siguiente Calculate
        // Difficulty, que al verla cambiada las recalcula todas.
        public static void GuardarReferenceNps(float valor)
        {
            try
            {
                referenceNps = Limitar(valor);
                EscribirClave(RutaSettings(), Seccion, ClaveReferenceNps, referenceNps);
                GuardarRespaldo(referenceNps);
            }
            catch (Exception ex)
            {
                MelonLogger.Warning("[Ajustes] guardar referencia: " + ex.Message);
            }
        }

        private static string RutaSettings()
        {
            // La carpeta de datos cambia segun como este instalado el juego
            // (PlayerData si es portable, Documents\Clone Hero si no).
            return RutasJuego.RutaSettings();
        }

        private static string RutaRespaldo()
        {
            return Path.Combine(MelonEnvironment.MelonLoaderDirectory, "mod-settings.txt");
        }

        public static void Cargar()
        {
            cargado = true;
            referenceNps = ReferenceNpsPorDefecto;
            try
            {
                string ruta = RutaSettings();
                float? leido = LeerClave(ruta, Seccion, ClaveReferenceNps);

                if (leido == null)
                {
                    // No esta en settings.ini: se recupera del respaldo si lo
                    // hay, y se vuelve a dejar escrita para que sea visible.
                    float valor = LeerRespaldo() ?? ReferenceNpsPorDefecto;
                    referenceNps = Limitar(valor);
                    EscribirClave(ruta, Seccion, ClaveReferenceNps, referenceNps);
                    MelonLogger.Msg("[Ajustes] " + ClaveReferenceNps + " no estaba; escrito con "
                                    + Texto(referenceNps));
                }
                else
                {
                    referenceNps = Limitar(leido.Value);
                    if (Math.Abs(referenceNps - leido.Value) > 0.0001f)
                    {
                        MelonLogger.Warning("[Ajustes] " + ClaveReferenceNps + " fuera de rango ("
                            + Texto(leido.Value) + "); se usa " + Texto(referenceNps));
                    }
                }
                slideshow = LeerOEscribir(ruta, ClaveSlideshow, SlideshowPorDefecto, 0f, 1f);
                slideshowSegundos = LeerOEscribir(ruta, ClaveSlideshowSegundos,
                    SegundosPorDefecto, SegundosMin, SegundosMax);

                sfxFin = LeerOEscribir(ruta, ClaveSfxFin, 1f, 0f, 1f);
                volumenSfx = LeerOEscribir(ruta, ClaveVolumenSfx, 1f, 0f, 1f);
                cancionAleatoria = LeerOEscribir(ruta, ClaveCancionAleatoria, 0f, 0f, 1f);
                mostrarDificultad = LeerOEscribir(ruta, ClaveMostrarDificultad, 1f, 0f, 1f);
                mostrarRacha = LeerOEscribir(ruta, ClaveMostrarRacha, 1f, 0f, 1f);
                rachaTamano = LeerOEscribir(ruta, ClaveRachaTamano, RachaTamanoPorDefecto,
                                            RachaTamanoMin, RachaTamanoMax);
                rachaColor = TextoOEscribir(ruta, ClaveRachaColor, RachaColorPorDefecto);
                rachaFuente = TextoOEscribir(ruta, ClaveRachaFuente, "");
                mostrarEstrella = LeerOEscribir(ruta, ClaveMostrarEstrella, 1f, 0f, 1f);
                estrellaTamano = LeerOEscribir(ruta, ClaveEstrellaTamano, EstrellaTamanoPorDefecto,
                                               RachaTamanoMin, RachaTamanoMax);
                estrellaColor = TextoOEscribir(ruta, ClaveEstrellaColor, EstrellaColorPorDefecto);
                estrellaFuente = TextoOEscribir(ruta, ClaveEstrellaFuente, "");
                rachaFps = LeerOEscribir(ruta, ClaveRachaFps, FpsPorDefecto, FpsMin, FpsMax);
                estrellaFps = LeerOEscribir(ruta, ClaveEstrellaFps, FpsPorDefecto, FpsMin, FpsMax);
                mostrarTiempo = LeerOEscribir(ruta, ClaveMostrarTiempo, 1f, 0f, 1f);
                tiempoTamano = LeerOEscribir(ruta, ClaveTiempoTamano, TiempoTamanoPorDefecto,
                                             TiempoTamanoMin, TiempoTamanoMax);
                tiempoColor = TextoOEscribir(ruta, ClaveTiempoColor, TiempoColorPorDefecto);
                tiempoFuente = TextoOEscribir(ruta, ClaveTiempoFuente, "");
                comprobar = LeerOEscribir(ruta, ClaveComprobar, 1f, 0f, 1f);

                GuardarRespaldo(referenceNps);
                MelonLogger.Msg("[Ajustes] ReferenceNps=" + Texto(referenceNps)
                    + "  slideshow=" + (slideshow >= 0.5f ? "si" : "no")
                    + "  segundos=" + Texto(slideshowSegundos)
                    + "  sfxFin=" + (sfxFin >= 0.5f ? "si" : "no")
                    + "  mostrarDificultad=" + (mostrarDificultad >= 0.5f ? "si" : "no")
                    + "  racha=" + (mostrarRacha >= 0.5f ? "si" : "no")
                    + "  estrella=" + (mostrarEstrella >= 0.5f ? "si" : "no"));
            }
            catch (Exception ex)
            {
                MelonLogger.Error("[Ajustes] " + ex);
            }
        }

        // Igual que LeerOEscribir pero para texto: hasta ahora todos los
        // ajustes del mod eran numeros.
        private static string TextoOEscribir(string ruta, string clave, string porDefecto)
        {
            string leido = LeerTexto(ruta, Seccion, clave);
            if (leido == null)
            {
                EscribirTexto(ruta, Seccion, clave, porDefecto);
                return porDefecto;
            }
            return leido;
        }

        // Lee una clave de [mods]; si no esta, la escribe con el valor por
        // defecto para que el usuario la encuentre. Devuelve el valor acotado.
        private static float LeerOEscribir(string ruta, string clave, float porDefecto,
                                           float min, float max)
        {
            float? leido = LeerClave(ruta, Seccion, clave);
            float v = leido ?? porDefecto;
            if (v < min) { v = min; }
            if (v > max) { v = max; }
            if (leido == null || Math.Abs(v - leido.Value) > 0.0001f)
            {
                EscribirClave(ruta, Seccion, clave, v);
            }
            return v;
        }

        // El fondo elegido se guarda APARTE, en [mods]. El ajuste del juego
        // (menu_background) tiene maximo 13 en su settings_schema.json, asi que
        // al arrancar recorta cualquier valor nuestro y vuelve a uno de serie:
        // por eso no se conservaba entre sesiones.
        public const string ClaveFondo = "menu_background_custom";

        public static int LeerFondoGuardado()
        {
            try
            {
                float? v = LeerClave(RutaSettings(), Seccion, ClaveFondo);
                return v == null ? -1 : (int)v.Value;
            }
            catch (Exception)
            {
                return -1;
            }
        }

        // Con que referencia se calcularon las dificultades la ultima vez. Si
        // cambia, los diff_global guardados ya no valen y hay que rehacerlos
        // todos; mientras no cambie, se pueden reaprovechar.
        public const string ClaveUltimaRef = "difficulty_last_ref";

        public static float UltimaRefUsada()
        {
            try
            {
                float? v = LeerClave(RutaSettings(), Seccion, ClaveUltimaRef);
                return v ?? -1f;
            }
            catch (Exception)
            {
                return -1f;
            }
        }

        public static void GuardarUltimaRef(float valor)
        {
            try
            {
                EscribirClave(RutaSettings(), Seccion, ClaveUltimaRef, valor);
            }
            catch (Exception ex)
            {
                MelonLogger.Warning("[Ajustes] guardar ultima ref: " + ex.Message);
            }
        }

        public static void GuardarFondo(int valor)
        {
            try
            {
                EscribirClave(RutaSettings(), Seccion, ClaveFondo, valor);
            }
            catch (Exception ex)
            {
                MelonLogger.Warning("[Ajustes] guardar fondo: " + ex.Message);
            }
        }

        // Conmuta el slideshow y lo persiste en settings.ini.
        public static void GuardarSlideshow(bool activo)
        {
            try
            {
                slideshow = activo ? 1f : 0f;
                EscribirClave(RutaSettings(), Seccion, ClaveSlideshow, slideshow);
            }
            catch (Exception ex)
            {
                MelonLogger.Warning("[Ajustes] guardar slideshow: " + ex.Message);
            }
        }

        // El intervalo, desde su fila de Settings > Video.
        public static void GuardarSlideshowSegundos(float segundos)
        {
            try
            {
                slideshowSegundos = Math.Max(SegundosMin, Math.Min(SegundosMax, segundos));
                EscribirClave(RutaSettings(), Seccion, ClaveSlideshowSegundos, slideshowSegundos);
            }
            catch (Exception ex)
            {
                MelonLogger.Warning("[Ajustes] guardar intervalo: " + ex.Message);
            }
        }

        private static float Limitar(float v)
        {
            if (v < ReferenceNpsMin) { return ReferenceNpsMin; }
            if (v > ReferenceNpsMax) { return ReferenceNpsMax; }
            return v;
        }

        private static string Texto(float v)
        {
            return v.ToString("0.###", CultureInfo.InvariantCulture);
        }

        // Acepta punto y coma como separador decimal: el juego escribe algunos
        // valores con la cultura local (hud_position_x = 0,08).
        private static bool Parsear(string s, out float v)
        {
            v = 0f;
            if (string.IsNullOrEmpty(s))
            {
                return false;
            }
            s = s.Trim().Replace(',', '.');
            return float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out v);
        }

        // ------------------------------------------------------------- INI --
        // Devuelve null si la clave no esta; "" es un valor valido y distinto.
        private static string LeerTexto(string ruta, string seccion, string clave)
        {
            if (!File.Exists(ruta))
            {
                return null;
            }
            string[] lineas = File.ReadAllLines(ruta);
            string actual = null;
            for (int i = 0; i < lineas.Length; i++)
            {
                string l = lineas[i].Trim();
                if (l.Length == 0 || l[0] == ';' || l[0] == '#')
                {
                    continue;
                }
                if (l[0] == '[' && l[l.Length - 1] == ']')
                {
                    actual = l.Substring(1, l.Length - 2).Trim();
                    continue;
                }
                if (!string.Equals(actual, seccion, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }
                int eq = l.IndexOf('=');
                if (eq > 0 && string.Equals(l.Substring(0, eq).Trim(), clave,
                                            StringComparison.OrdinalIgnoreCase))
                {
                    return l.Substring(eq + 1).Trim();
                }
            }
            return null;
        }

        private static float? LeerClave(string ruta, string seccion, string clave)
        {
            if (!File.Exists(ruta))
            {
                return null;
            }
            string[] lineas = File.ReadAllLines(ruta);
            string actual = null;
            for (int i = 0; i < lineas.Length; i++)
            {
                string l = lineas[i].Trim();
                if (l.Length == 0 || l[0] == ';' || l[0] == '#')
                {
                    continue;
                }
                if (l[0] == '[' && l[l.Length - 1] == ']')
                {
                    actual = l.Substring(1, l.Length - 2).Trim();
                    continue;
                }
                if (!string.Equals(actual, seccion, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }
                int eq = l.IndexOf('=');
                if (eq <= 0)
                {
                    continue;
                }
                if (!string.Equals(l.Substring(0, eq).Trim(), clave, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }
                if (Parsear(l.Substring(eq + 1), out float v))
                {
                    return v;
                }
                return null;
            }
            return null;
        }

        private static void EscribirClave(string ruta, string seccion, string clave, float valor)
        {
            EscribirTexto(ruta, seccion, clave, Texto(valor));
        }

        // Inserta o actualiza la clave conservando el resto del archivo intacto.
        private static void EscribirTexto(string ruta, string seccion, string clave, string valor)
        {
            List<string> lineas = File.Exists(ruta)
                ? new List<string>(File.ReadAllLines(ruta))
                : new List<string>();

            string nueva = clave + " = " + valor;
            int inicioSeccion = -1;
            int finSeccion = -1;
            string actual = null;

            for (int i = 0; i < lineas.Count; i++)
            {
                string l = lineas[i].Trim();
                if (l.Length >= 2 && l[0] == '[' && l[l.Length - 1] == ']')
                {
                    string nombre = l.Substring(1, l.Length - 2).Trim();
                    if (string.Equals(nombre, seccion, StringComparison.OrdinalIgnoreCase))
                    {
                        inicioSeccion = i;
                    }
                    else if (inicioSeccion >= 0 && finSeccion < 0)
                    {
                        finSeccion = i;
                    }
                    actual = nombre;
                    continue;
                }
                if (inicioSeccion >= 0 && finSeccion < 0
                    && string.Equals(actual, seccion, StringComparison.OrdinalIgnoreCase))
                {
                    int eq = l.IndexOf('=');
                    if (eq > 0 && string.Equals(l.Substring(0, eq).Trim(), clave,
                                                StringComparison.OrdinalIgnoreCase))
                    {
                        lineas[i] = nueva;          // ya existia: se actualiza
                        Volcar(ruta, lineas);
                        return;
                    }
                }
            }

            if (inicioSeccion < 0)
            {
                if (lineas.Count > 0 && lineas[lineas.Count - 1].Trim().Length != 0)
                {
                    lineas.Add("");
                }
                lineas.Add("[" + seccion + "]");
                lineas.Add(nueva);
            }
            else
            {
                int donde = (finSeccion >= 0) ? finSeccion : lineas.Count;
                lineas.Insert(donde, nueva);
            }
            Volcar(ruta, lineas);
        }

        private static void Volcar(string ruta, List<string> lineas)
        {
            File.WriteAllText(ruta, string.Join(Environment.NewLine, lineas)
                                    + Environment.NewLine, new UTF8Encoding(false));
        }

        // ---------------------------------------------------------- respaldo -
        private static float? LeerRespaldo()
        {
            try
            {
                string r = RutaRespaldo();
                if (!File.Exists(r))
                {
                    return null;
                }
                string[] lineas = File.ReadAllLines(r);
                for (int i = 0; i < lineas.Length; i++)
                {
                    int eq = lineas[i].IndexOf('=');
                    if (eq <= 0)
                    {
                        continue;
                    }
                    if (string.Equals(lineas[i].Substring(0, eq).Trim(), ClaveReferenceNps,
                                      StringComparison.OrdinalIgnoreCase)
                        && Parsear(lineas[i].Substring(eq + 1), out float v))
                    {
                        return v;
                    }
                }
            }
            catch (Exception)
            {
            }
            return null;
        }

        private static void GuardarRespaldo(float valor)
        {
            try
            {
                File.WriteAllText(RutaRespaldo(),
                    ClaveReferenceNps + " = " + Texto(valor) + Environment.NewLine,
                    new UTF8Encoding(false));
            }
            catch (Exception)
            {
            }
        }
    }
}
